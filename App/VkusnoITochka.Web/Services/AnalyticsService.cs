using System.Text;
using Microsoft.Data.SqlClient;
using VkusnoITochka.Web.Models;

namespace VkusnoITochka.Web.Services;

/// <summary>
/// Сервис аналитического модуля и веб-отчётности на основе SQL VIEW (Роль №5).
/// </summary>
public sealed class AnalyticsService
{
    private readonly DatabaseConnectionFactory _db;

    public AnalyticsService(DatabaseConnectionFactory db)
    {
        _db = db;
    }

    public async Task<List<SalesAnalyticsRow>> GetSalesAnalyticsAsync(
        DateTime? dateFrom,
        DateTime? dateTo,
        int? restaurantId,
        string? channel,
        CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT SaleDate, RestaurantID, RestaurantName, City, OrderChannel, PaymentMethod, OrdersCount, TotalRevenue, AvgCheck
            FROM dbo.vw_SalesAnalytics
            WHERE (@DateFrom IS NULL OR SaleDate >= @DateFrom)
              AND (@DateTo IS NULL OR SaleDate <= @DateTo)
              AND (@RestaurantID IS NULL OR RestaurantID = @RestaurantID)
              AND (@Channel IS NULL OR OrderChannel = @Channel)
            ORDER BY SaleDate DESC, TotalRevenue DESC;
            """;

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@DateFrom", (object?)dateFrom?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DateTo", (object?)dateTo?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@RestaurantID", (object?)restaurantId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Channel", string.IsNullOrWhiteSpace(channel) ? DBNull.Value : channel);

        var rows = new List<SalesAnalyticsRow>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            rows.Add(new SalesAnalyticsRow
            {
                SaleDate = r.GetDateTime(0),
                RestaurantId = r.GetInt32(1),
                RestaurantName = r.GetString(2),
                City = r.GetString(3),
                OrderChannel = r.GetString(4),
                PaymentMethod = r.GetString(5),
                OrdersCount = r.GetInt32(6),
                TotalRevenue = r.GetDecimal(7),
                AvgCheck = r.GetDecimal(8)
            });
        }
        return rows;
    }

    public async Task<List<MenuPopularityRow>> GetMenuPopularityAsync(CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT MenuItemID, CategoryName, ItemName, Price, PortionCost, PortionsSold, Revenue, TotalIngredientCost, GrossMargin, FoodCostPercent
            FROM dbo.vw_MenuPopularityAndMargin
            ORDER BY PortionsSold DESC, Revenue DESC;
            """;

        await using var cmd = new SqlCommand(sql, conn);
        var rows = new List<MenuPopularityRow>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            rows.Add(new MenuPopularityRow
            {
                MenuItemId = r.GetInt32(0),
                CategoryName = r.GetString(1),
                ItemName = r.GetString(2),
                Price = r.GetDecimal(3),
                PortionCost = r.GetDecimal(4),
                PortionsSold = r.GetInt32(5),
                Revenue = r.GetDecimal(6),
                TotalIngredientCost = r.GetDecimal(7),
                GrossMargin = r.GetDecimal(8),
                FoodCostPercent = r.GetDecimal(9)
            });
        }
        return rows;
    }

    public async Task<List<CriticalStockRow>> GetCriticalStockAsync(int? restaurantId = null, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT RestaurantID, RestaurantName, City, IngredientID, IngredientName, Unit, CurrentQuantity, MinStockLevel, StockRatio, StockStatus
            FROM dbo.vw_CriticalStockAlerts
            WHERE (@RestaurantID IS NULL OR RestaurantID = @RestaurantID)
            ORDER BY StockRatio ASC, RestaurantName;
            """;

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RestaurantID", (object?)restaurantId ?? DBNull.Value);

        var rows = new List<CriticalStockRow>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            rows.Add(new CriticalStockRow
            {
                RestaurantId = r.GetInt32(0),
                RestaurantName = r.GetString(1),
                City = r.GetString(2),
                IngredientId = r.GetInt32(3),
                IngredientName = r.GetString(4),
                Unit = r.GetString(5),
                CurrentQuantity = r.GetDecimal(6),
                MinStockLevel = r.GetDecimal(7),
                StockRatio = r.GetDecimal(8),
                StockStatus = r.GetString(9)
            });
        }
        return rows;
    }

    public async Task<List<IngredientMovementRow>> GetIngredientMovementsAsync(int? restaurantId = null, CancellationToken ct = default)
    {
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT RestaurantID, RestaurantName, IngredientName, Unit, SuppliedQty, OrderUsedQty, WriteOffQty, SuppliedCost, OrderUsedCost, WriteOffCost
            FROM dbo.vw_IngredientMovementSummary
            WHERE (@RestaurantID IS NULL OR RestaurantID = @RestaurantID)
            ORDER BY RestaurantName, OrderUsedCost DESC;
            """;

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RestaurantID", (object?)restaurantId ?? DBNull.Value);

        var rows = new List<IngredientMovementRow>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            rows.Add(new IngredientMovementRow
            {
                RestaurantId = r.GetInt32(0),
                RestaurantName = r.GetString(1),
                IngredientName = r.GetString(2),
                Unit = r.GetString(3),
                SuppliedQty = r.GetDecimal(4),
                OrderUsedQty = r.GetDecimal(5),
                WriteOffQty = r.GetDecimal(6),
                SuppliedCost = r.GetDecimal(7),
                OrderUsedCost = r.GetDecimal(8),
                WriteOffCost = r.GetDecimal(9)
            });
        }
        return rows;
    }

    public static byte[] BuildSalesCsv(IEnumerable<SalesAnalyticsRow> sales)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Дата;Ресторан;Город;Канал продаж;Способ оплаты;Заказов;Выручка (руб.);Средний чек (руб.)");
        foreach (var row in sales)
        {
            sb.AppendLine($"{row.SaleDate:yyyy-MM-dd};{row.RestaurantName};{row.City};{row.OrderChannel};{row.PaymentMethod};{row.OrdersCount};{row.TotalRevenue:F2};{row.AvgCheck:F2}");
        }
        var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        return utf8Bom.GetBytes(sb.ToString());
    }
}
