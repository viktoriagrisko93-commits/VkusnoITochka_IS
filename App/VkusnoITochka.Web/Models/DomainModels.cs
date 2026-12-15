namespace VkusnoITochka.Web.Models;

public sealed class Restaurant
{
    public int RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool HasDriveThru { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AppUser
{
    public int UserId { get; set; }
    public int? RestaurantId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public sealed class MenuCategory
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class MenuItemModel
{
    public int MenuItemId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Calories { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public sealed class IngredientModel
{
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public decimal MinStockLevel { get; set; }
}

public sealed class RecipeItemModel
{
    public int RecipeId { get; set; }
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal QuantityPerPortion { get; set; }
}

public sealed class RestaurantStockModel
{
    public int StockId { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal MinStockLevel { get; set; }
    public string StockStatus { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}

public sealed class SupplierModel
{
    public int SupplierId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

public sealed class CartItem
{
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => Price * Quantity;
}

public sealed class OrderModel
{
    public int OrderId { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public int CustomerUserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDateTime { get; set; }
    public string OrderChannel { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<OrderLineModel> Items { get; set; } = [];
}

public sealed class OrderLineModel
{
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public sealed class PlaceOrderResult
{
    public bool Success { get; set; }
    public int? OrderId { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> LowStockWarnings { get; set; } = [];
}

public sealed class SalesAnalyticsRow
{
    public DateTime SaleDate { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string OrderChannel { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AvgCheck { get; set; }
}

public sealed class MenuPopularityRow
{
    public int MenuItemId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal PortionCost { get; set; }
    public int PortionsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal TotalIngredientCost { get; set; }
    public decimal GrossMargin { get; set; }
    public decimal FoodCostPercent { get; set; }
}

public sealed class CriticalStockRow
{
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal MinStockLevel { get; set; }
    public decimal StockRatio { get; set; }
    public string StockStatus { get; set; } = string.Empty;
}

public sealed class IngredientMovementRow
{
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal SuppliedQty { get; set; }
    public decimal OrderUsedQty { get; set; }
    public decimal WriteOffQty { get; set; }
    public decimal SuppliedCost { get; set; }
    public decimal OrderUsedCost { get; set; }
    public decimal WriteOffCost { get; set; }
}
