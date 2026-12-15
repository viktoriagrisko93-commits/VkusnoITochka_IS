using Microsoft.Data.SqlClient;
using VkusnoITochka.Web.Models;

namespace VkusnoITochka.Web.Services;

/// <summary>
/// Сервис управления ресторанами, меню, техкартами и складскими остатками (Роль №3 Backend).
/// </summary>
public sealed class MenuAndStockService
{
    private readonly DatabaseConnectionFactory _db;

    public MenuAndStockService(DatabaseConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<Restaurant>> GetRestaurantsAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "SELECT RestaurantID, [Name], City, [Address], HasDriveThru, IsActive FROM dbo.Restaurants WHERE IsActive = 1 ORDER BY RestaurantID;";
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<Restaurant>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new Restaurant
            {
                RestaurantId = r.GetInt32(0),
                Name = r.GetString(1),
                City = r.GetString(2),
                Address = r.GetString(3),
                HasDriveThru = r.GetBoolean(4),
                IsActive = r.GetBoolean(5)
            });
        }
        return list;
    }

    public async Task<List<MenuCategory>> GetCategoriesAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "SELECT CategoryID, CategoryName, SortOrder FROM dbo.MenuCategories ORDER BY SortOrder;";
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<MenuCategory>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new MenuCategory
            {
                CategoryId = r.GetInt32(0),
                CategoryName = r.GetString(1),
                SortOrder = r.GetInt32(2)
            });
        }
        return list;
    }

    public async Task<List<MenuItemModel>> GetMenuItemsAsync(int? categoryId = null, bool onlyAvailable = true, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        var sql = """
            SELECT mi.MenuItemID, mi.CategoryID, mc.CategoryName, mi.ItemName,
                   ISNULL(mi.Description, N''), mi.Price, mi.Calories, ISNULL(mi.ImageUrl, N''), mi.IsAvailable
            FROM dbo.MenuItems mi
            INNER JOIN dbo.MenuCategories mc ON mc.CategoryID = mi.CategoryID
            WHERE (@OnlyAvailable = 0 OR mi.IsAvailable = 1)
              AND (@CategoryID IS NULL OR mi.CategoryID = @CategoryID)
            ORDER BY mc.SortOrder, mi.ItemName;
            """;
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@OnlyAvailable", onlyAvailable ? 1 : 0);
        cmd.Parameters.AddWithValue("@CategoryID", (object?)categoryId ?? DBNull.Value);

        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<MenuItemModel>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new MenuItemModel
            {
                MenuItemId = r.GetInt32(0),
                CategoryId = r.GetInt32(1),
                CategoryName = r.GetString(2),
                ItemName = r.GetString(3),
                Description = r.GetString(4),
                Price = r.GetDecimal(5),
                Calories = r.GetInt32(6),
                ImageUrl = r.GetString(7),
                IsAvailable = r.GetBoolean(8)
            });
        }
        return list;
    }

    public async Task AddMenuItemAsync(int categoryId, string itemName, string description, decimal price, int calories, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            INSERT INTO dbo.MenuItems (CategoryID, ItemName, Description, Price, Calories, ImageUrl, IsAvailable)
            VALUES (@CategoryID, @ItemName, @Description, @Price, @Calories, N'/images/menu/custom.png', 1);
            """;
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
        cmd.Parameters.AddWithValue("@ItemName", itemName.Trim());
        cmd.Parameters.AddWithValue("@Description", description.Trim());
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.Parameters.AddWithValue("@Calories", calories);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task ToggleMenuItemAvailabilityAsync(int menuItemId, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "UPDATE dbo.MenuItems SET IsAvailable = CASE WHEN IsAvailable = 1 THEN 0 ELSE 1 END WHERE MenuItemID = @Id;";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", menuItemId);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<List<IngredientModel>> GetIngredientsAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "SELECT IngredientID, IngredientName, Unit, UnitCost, MinStockLevel FROM dbo.Ingredients ORDER BY IngredientName;";
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<IngredientModel>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new IngredientModel
            {
                IngredientId = r.GetInt32(0),
                IngredientName = r.GetString(1),
                Unit = r.GetString(2),
                UnitCost = r.GetDecimal(3),
                MinStockLevel = r.GetDecimal(4)
            });
        }
        return list;
    }

    public async Task<List<RecipeItemModel>> GetRecipesAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT rec.RecipeID, rec.MenuItemID, mi.ItemName, rec.IngredientID, i.IngredientName, i.Unit, rec.QuantityPerPortion
            FROM dbo.Recipes rec
            INNER JOIN dbo.MenuItems mi ON mi.MenuItemID = rec.MenuItemID
            INNER JOIN dbo.Ingredients i ON i.IngredientID = rec.IngredientID
            ORDER BY mi.ItemName, i.IngredientName;
            """;
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<RecipeItemModel>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new RecipeItemModel
            {
                RecipeId = r.GetInt32(0),
                MenuItemId = r.GetInt32(1),
                ItemName = r.GetString(2),
                IngredientId = r.GetInt32(3),
                IngredientName = r.GetString(4),
                Unit = r.GetString(5),
                QuantityPerPortion = r.GetDecimal(6)
            });
        }
        return list;
    }

    public async Task UpsertRecipeAsync(int menuItemId, int ingredientId, decimal quantityPerPortion, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            IF EXISTS (SELECT 1 FROM dbo.Recipes WHERE MenuItemID = @MenuItemID AND IngredientID = @IngredientID)
                UPDATE dbo.Recipes SET QuantityPerPortion = @Qty WHERE MenuItemID = @MenuItemID AND IngredientID = @IngredientID;
            ELSE
                INSERT INTO dbo.Recipes (MenuItemID, IngredientID, QuantityPerPortion) VALUES (@MenuItemID, @IngredientID, @Qty);
            """;
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MenuItemID", menuItemId);
        cmd.Parameters.AddWithValue("@IngredientID", ingredientId);
        cmd.Parameters.AddWithValue("@Qty", quantityPerPortion);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<List<SupplierModel>> GetSuppliersAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = "SELECT SupplierID, CompanyName, ContactPhone, City FROM dbo.Suppliers ORDER BY CompanyName;";
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<SupplierModel>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new SupplierModel
            {
                SupplierId = r.GetInt32(0),
                CompanyName = r.GetString(1),
                ContactPhone = r.GetString(2),
                City = r.GetString(3)
            });
        }
        return list;
    }

    public async Task<List<RestaurantStockModel>> GetRestaurantStockAsync(int restaurantId, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT StockID, RestaurantID, RestaurantName, IngredientID, IngredientName, Unit,
                   CurrentQuantity, MinStockLevel, StockStatus, UpdatedAt
            FROM dbo.vw_CriticalStockAlerts
            WHERE RestaurantID = @RestaurantID
            ORDER BY StockRatio ASC, IngredientName;
            """;
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var list = new List<RestaurantStockModel>();
        while (await r.ReadAsync(ct))
        {
            list.Add(new RestaurantStockModel
            {
                StockId = r.GetInt32(0),
                RestaurantId = r.GetInt32(1),
                RestaurantName = r.GetString(2),
                IngredientId = r.GetInt32(3),
                IngredientName = r.GetString(4),
                Unit = r.GetString(5),
                CurrentQuantity = r.GetDecimal(6),
                MinStockLevel = r.GetDecimal(7),
                StockStatus = r.GetString(8),
                UpdatedAt = r.GetDateTime(9)
            });
        }
        return list;
    }

    public async Task<(bool Success, string Message)> RegisterSupplyOrWriteOffAsync(
        int restaurantId,
        int ingredientId,
        int? supplierId,
        string movementType,
        decimal quantity,
        CancellationToken ct = default)
    {
        if (quantity <= 0)
            return (false, "Количество должно быть больше нуля.");

        await using var conn = await _db.OpenConnectionAsync(ct);
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(ct);
        try
        {
            if (movementType == "Списание")
            {
                const string checkSql = "SELECT CurrentQuantity FROM dbo.RestaurantStock WITH (UPDLOCK) WHERE RestaurantID = @R AND IngredientID = @I;";
                await using var chk = new SqlCommand(checkSql, conn, tx);
                chk.Parameters.AddWithValue("@R", restaurantId);
                chk.Parameters.AddWithValue("@I", ingredientId);
                var currentObj = await chk.ExecuteScalarAsync(ct);
                var current = currentObj is decimal d ? d : 0m;
                if (current < quantity)
                {
                    await tx.RollbackAsync(ct);
                    return (false, $"Нельзя списать {quantity:N2}: на складе доступно только {current:N2}.");
                }

                const string upd = "UPDATE dbo.RestaurantStock SET CurrentQuantity = CurrentQuantity - @Q, UpdatedAt = SYSUTCDATETIME() WHERE RestaurantID = @R AND IngredientID = @I;";
                await using var uCmd = new SqlCommand(upd, conn, tx);
                uCmd.Parameters.AddWithValue("@Q", quantity);
                uCmd.Parameters.AddWithValue("@R", restaurantId);
                uCmd.Parameters.AddWithValue("@I", ingredientId);
                await uCmd.ExecuteNonQueryAsync(ct);
            }
            else
            {
                const string upsert = """
                    IF EXISTS (SELECT 1 FROM dbo.RestaurantStock WHERE RestaurantID = @R AND IngredientID = @I)
                        UPDATE dbo.RestaurantStock SET CurrentQuantity = CurrentQuantity + @Q, UpdatedAt = SYSUTCDATETIME() WHERE RestaurantID = @R AND IngredientID = @I;
                    ELSE
                        INSERT INTO dbo.RestaurantStock (RestaurantID, IngredientID, CurrentQuantity, UpdatedAt) VALUES (@R, @I, @Q, SYSUTCDATETIME());
                    """;
                await using var pCmd = new SqlCommand(upsert, conn, tx);
                pCmd.Parameters.AddWithValue("@Q", quantity);
                pCmd.Parameters.AddWithValue("@R", restaurantId);
                pCmd.Parameters.AddWithValue("@I", ingredientId);
                await pCmd.ExecuteNonQueryAsync(ct);
            }

            const string movSql = """
                INSERT INTO dbo.StockMovements (RestaurantID, IngredientID, SupplierID, OrderID, MovementType, Quantity, MovementDate)
                VALUES (@R, @I, @Sup, NULL, @Type, @Q, SYSUTCDATETIME());
                """;
            await using (var mCmd = new SqlCommand(movSql, conn, tx))
            {
                mCmd.Parameters.AddWithValue("@R", restaurantId);
                mCmd.Parameters.AddWithValue("@I", ingredientId);
                mCmd.Parameters.AddWithValue("@Sup", (object?)supplierId ?? DBNull.Value);
                mCmd.Parameters.AddWithValue("@Type", movementType);
                mCmd.Parameters.AddWithValue("@Q", quantity);
                await mCmd.ExecuteNonQueryAsync(ct);
            }

            await tx.CommitAsync(ct);
            return (true, $"Операция «{movementType}» ({quantity:N2}) успешно проведена.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return (false, $"Ошибка складской операции: {ex.Message}");
        }
    }
}
