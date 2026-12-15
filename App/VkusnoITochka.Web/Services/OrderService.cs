using Microsoft.Data.SqlClient;
using VkusnoITochka.Web.Models;

namespace VkusnoITochka.Web.Services;

/// <summary>
/// Сервис оформления заказов с транзакционной проверкой и списанием сырья по техкартам (Роль №3 Backend).
/// </summary>
public sealed class OrderService
{
    private readonly DatabaseConnectionFactory _db;

    public OrderService(DatabaseConnectionFactory db)
    {
        _db = db;
    }

    public async Task<PlaceOrderResult> PlaceOrderAsync(
        int restaurantId,
        int customerUserId,
        string orderChannel,
        string paymentMethod,
        IReadOnlyList<CartItem> cartItems,
        CancellationToken ct = default)
    {
        if (cartItems.Count == 0)
            return new PlaceOrderResult { Success = false, Message = "Корзина пуста." };

        await using var conn = await _db.OpenConnectionAsync(ct);
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);

        try
        {
            // 1. Получаем актуальные цены и названия блюд из БД
            var itemIds = cartItems.Select(c => c.MenuItemId).Distinct().ToList();
            var dbItems = new Dictionary<int, (string Name, decimal Price, bool IsAvailable)>();

            foreach (var id in itemIds)
            {
                const string itemSql = "SELECT ItemName, Price, IsAvailable FROM dbo.MenuItems WHERE MenuItemID = @Id;";
                await using var itemCmd = new SqlCommand(itemSql, conn, tx);
                itemCmd.Parameters.AddWithValue("@Id", id);
                await using var r = await itemCmd.ExecuteReaderAsync(ct);
                if (!await r.ReadAsync(ct))
                {
                    await tx.RollbackAsync(ct);
                    return new PlaceOrderResult { Success = false, Message = $"Блюдо #{id} не найдено в меню." };
                }
                var available = r.GetBoolean(2);
                var name = r.GetString(0);
                if (!available)
                {
                    await tx.RollbackAsync(ct);
                    return new PlaceOrderResult { Success = false, Message = $"Блюдо «{name}» находится в стоп-листе." };
                }
                dbItems[id] = (name, r.GetDecimal(1), available);
            }

            // 2. Суммируем потребность в каждом ингредиенте по технологическим картам (Recipes)
            var requiredIngredients = new Dictionary<int, decimal>();
            foreach (var cartItem in cartItems)
            {
                const string recipeSql = """
                    SELECT IngredientID, QuantityPerPortion
                    FROM dbo.Recipes
                    WHERE MenuItemID = @MenuItemID;
                    """;
                await using var recCmd = new SqlCommand(recipeSql, conn, tx);
                recCmd.Parameters.AddWithValue("@MenuItemID", cartItem.MenuItemId);
                await using var r = await recCmd.ExecuteReaderAsync(ct);
                while (await r.ReadAsync(ct))
                {
                    var ingId = r.GetInt32(0);
                    var perPortion = r.GetDecimal(1);
                    requiredIngredients[ingId] = requiredIngredients.GetValueOrDefault(ingId) + perPortion * cartItem.Quantity;
                }
            }

            // 3. Проверяем достаточность остатков на складе выбранного ресторана (с блокировкой строк UPDLOCK)
            var lowStockWarnings = new List<string>();
            foreach (var (ingId, needQty) in requiredIngredients)
            {
                const string stockSql = """
                    SELECT rs.CurrentQuantity, i.IngredientName, i.Unit, i.MinStockLevel
                    FROM dbo.RestaurantStock rs WITH (UPDLOCK, ROWLOCK)
                    INNER JOIN dbo.Ingredients i ON i.IngredientID = rs.IngredientID
                    WHERE rs.RestaurantID = @RestaurantID AND rs.IngredientID = @IngredientID;
                    """;
                await using var stCmd = new SqlCommand(stockSql, conn, tx);
                stCmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
                stCmd.Parameters.AddWithValue("@IngredientID", ingId);

                await using var r = await stCmd.ExecuteReaderAsync(ct);
                if (!await r.ReadAsync(ct))
                {
                    await tx.RollbackAsync(ct);
                    return new PlaceOrderResult
                    {
                        Success = false,
                        Message = $"На складе выбранного ресторана отсутствует позиция ингредиента #{ingId}."
                    };
                }

                var currentQty = r.GetDecimal(0);
                var ingName = r.GetString(1);
                var unit = r.GetString(2);
                var minLevel = r.GetDecimal(3);

                if (currentQty < needQty)
                {
                    await tx.RollbackAsync(ct);
                    return new PlaceOrderResult
                    {
                        Success = false,
                        Message = $"Недостаточно ингредиента «{ingName}» на складе ресторана: требуется {needQty:N2} {unit}, в наличии {currentQty:N2} {unit}."
                    };
                }

                if (currentQty - needQty <= minLevel)
                {
                    lowStockWarnings.Add($"{ingName} (остаток после заказа: {currentQty - needQty:N2} {unit})");
                }
            }

            // 4. Создаём заказ и рассчитываем TotalAmount
            decimal totalAmount = 0m;
            foreach (var c in cartItems)
                totalAmount += dbItems[c.MenuItemId].Price * c.Quantity;

            const string insertOrderSql = """
                INSERT INTO dbo.Orders (RestaurantID, CustomerUserID, OrderDateTime, OrderChannel, PaymentMethod, [Status], TotalAmount)
                OUTPUT INSERTED.OrderID
                VALUES (@RestaurantID, @CustomerUserID, SYSUTCDATETIME(), @OrderChannel, @PaymentMethod, N'Новый', @TotalAmount);
                """;
            int orderId;
            await using (var ordCmd = new SqlCommand(insertOrderSql, conn, tx))
            {
                ordCmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
                ordCmd.Parameters.AddWithValue("@CustomerUserID", customerUserId);
                ordCmd.Parameters.AddWithValue("@OrderChannel", orderChannel);
                ordCmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                ordCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                orderId = (int)(await ordCmd.ExecuteScalarAsync(ct))!;
            }

            // 5. Добавляем строки заказа (OrderItems)
            foreach (var c in cartItems)
            {
                var unitPrice = dbItems[c.MenuItemId].Price;
                var lineTotal = unitPrice * c.Quantity;
                const string insertLineSql = """
                    INSERT INTO dbo.OrderItems (OrderID, MenuItemID, Quantity, UnitPrice, LineTotal)
                    VALUES (@OrderID, @MenuItemID, @Quantity, @UnitPrice, @LineTotal);
                    """;
                await using var lineCmd = new SqlCommand(insertLineSql, conn, tx);
                lineCmd.Parameters.AddWithValue("@OrderID", orderId);
                lineCmd.Parameters.AddWithValue("@MenuItemID", c.MenuItemId);
                lineCmd.Parameters.AddWithValue("@Quantity", c.Quantity);
                lineCmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                lineCmd.Parameters.AddWithValue("@LineTotal", lineTotal);
                await lineCmd.ExecuteNonQueryAsync(ct);
            }

            // 6. Списываем остатки со склада RestaurantStock и фиксируем в StockMovements
            foreach (var (ingId, needQty) in requiredIngredients)
            {
                const string deductSql = """
                    UPDATE dbo.RestaurantStock
                    SET CurrentQuantity = CurrentQuantity - @Qty,
                        UpdatedAt = SYSUTCDATETIME()
                    WHERE RestaurantID = @RestaurantID AND IngredientID = @IngredientID;
                    """;
                await using (var dedCmd = new SqlCommand(deductSql, conn, tx))
                {
                    dedCmd.Parameters.AddWithValue("@Qty", needQty);
                    dedCmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
                    dedCmd.Parameters.AddWithValue("@IngredientID", ingId);
                    await dedCmd.ExecuteNonQueryAsync(ct);
                }

                const string moveSql = """
                    INSERT INTO dbo.StockMovements (RestaurantID, IngredientID, SupplierID, OrderID, MovementType, Quantity, MovementDate)
                    VALUES (@RestaurantID, @IngredientID, NULL, @OrderID, N'Расход по заказу', @Qty, SYSUTCDATETIME());
                    """;
                await using (var movCmd = new SqlCommand(moveSql, conn, tx))
                {
                    movCmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
                    movCmd.Parameters.AddWithValue("@IngredientID", ingId);
                    movCmd.Parameters.AddWithValue("@OrderID", orderId);
                    movCmd.Parameters.AddWithValue("@Qty", needQty);
                    await movCmd.ExecuteNonQueryAsync(ct);
                }
            }

            await tx.CommitAsync(ct);
            return new PlaceOrderResult
            {
                Success = true,
                OrderId = orderId,
                Message = $"Заказ №{orderId} успешно оформлен на сумму {totalAmount:N2} ₽. Ингредиенты списаны со склада.",
                LowStockWarnings = lowStockWarnings
            };
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return new PlaceOrderResult
            {
                Success = false,
                Message = $"Ошибка оформления заказа: {ex.Message}"
            };
        }
    }

    public async Task<List<OrderModel>> GetCustomerOrdersAsync(int customerUserId, CancellationToken ct = default)
    {
        return await QueryOrdersAsync("WHERE o.CustomerUserID = @UserId", cmd => cmd.Parameters.AddWithValue("@UserId", customerUserId), ct);
    }

    public async Task<List<OrderModel>> GetRestaurantOrdersAsync(int? restaurantId, CancellationToken ct = default)
    {
        if (restaurantId.HasValue)
            return await QueryOrdersAsync("WHERE o.RestaurantID = @RestaurantID", cmd => cmd.Parameters.AddWithValue("@RestaurantID", restaurantId.Value), ct);

        return await QueryOrdersAsync(string.Empty, _ => { }, ct);
    }

    public async Task UpdateOrderStatusAsync(int orderId, string newStatus, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "UPDATE dbo.Orders SET [Status] = @Status WHERE OrderID = @OrderID;";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Status", newStatus);
        cmd.Parameters.AddWithValue("@OrderID", orderId);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task<List<OrderModel>> QueryOrdersAsync(string whereClause, Action<SqlCommand> bindParams, CancellationToken ct)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        var sql = $"""
            SELECT TOP (60)
                o.OrderID, o.RestaurantID, r.[Name], o.CustomerUserID, u.FullName,
                o.OrderDateTime, o.OrderChannel, o.PaymentMethod, o.[Status], o.TotalAmount
            FROM dbo.Orders o
            INNER JOIN dbo.Restaurants r ON r.RestaurantID = o.RestaurantID
            INNER JOIN dbo.Users u ON u.UserID = o.CustomerUserID
            {whereClause}
            ORDER BY o.OrderDateTime DESC, o.OrderID DESC;
            """;

        var orders = new List<OrderModel>();
        await using (var cmd = new SqlCommand(sql, conn))
        {
            bindParams(cmd);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
            {
                orders.Add(new OrderModel
                {
                    OrderId = r.GetInt32(0),
                    RestaurantId = r.GetInt32(1),
                    RestaurantName = r.GetString(2),
                    CustomerUserId = r.GetInt32(3),
                    CustomerName = r.GetString(4),
                    OrderDateTime = r.GetDateTime(5),
                    OrderChannel = r.GetString(6),
                    PaymentMethod = r.GetString(7),
                    Status = r.GetString(8),
                    TotalAmount = r.GetDecimal(9)
                });
            }
        }

        if (orders.Count == 0)
            return orders;

        var ids = string.Join(",", orders.Select(o => o.OrderId));
        var linesSql = $"""
            SELECT oi.OrderID, mi.ItemName, oi.Quantity, oi.UnitPrice, oi.LineTotal
            FROM dbo.OrderItems oi
            INNER JOIN dbo.MenuItems mi ON mi.MenuItemID = oi.MenuItemID
            WHERE oi.OrderID IN ({ids});
            """;

        var map = orders.ToDictionary(o => o.OrderId);
        await using var lineCmd = new SqlCommand(linesSql, conn);
        await using var lr = await lineCmd.ExecuteReaderAsync(ct);
        while (await lr.ReadAsync(ct))
        {
            var oid = lr.GetInt32(0);
            if (map.TryGetValue(oid, out var order))
            {
                order.Items.Add(new OrderLineModel
                {
                    ItemName = lr.GetString(1),
                    Quantity = lr.GetInt32(2),
                    UnitPrice = lr.GetDecimal(3),
                    LineTotal = lr.GetDecimal(4)
                });
            }
        }

        return orders;
    }
}
