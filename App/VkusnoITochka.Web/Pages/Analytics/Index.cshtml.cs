using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages.Analytics;

[Authorize(Roles = "Analyst,Manager")]
public class IndexModel : PageModel
{
    private readonly AnalyticsService _analytics;
    private readonly MenuAndStockService _menuService;

    public IndexModel(AnalyticsService analytics, MenuAndStockService menuService)
    {
        _analytics = analytics;
        _menuService = menuService;
    }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? RestaurantId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Channel { get; set; }

    public List<Restaurant> Restaurants { get; set; } = [];
    public List<SalesAnalyticsRow> SalesRows { get; set; } = [];
    public List<MenuPopularityRow> PopularityRows { get; set; } = [];
    public List<CriticalStockRow> CriticalStockRows { get; set; } = [];
    public List<IngredientMovementRow> MovementRows { get; set; } = [];

    public async Task OnGetAsync()
    {
        Restaurants = await _menuService.GetRestaurantsAsync();
        SalesRows = await _analytics.GetSalesAnalyticsAsync(DateFrom, DateTo, RestaurantId, Channel);
        PopularityRows = await _analytics.GetMenuPopularityAsync();
        CriticalStockRows = await _analytics.GetCriticalStockAsync(RestaurantId);
        MovementRows = await _analytics.GetIngredientMovementsAsync(RestaurantId);
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var sales = await _analytics.GetSalesAnalyticsAsync(DateFrom, DateTo, RestaurantId, Channel);
        var bytes = AnalyticsService.BuildSalesCsv(sales);
        return File(bytes, "text/csv; charset=utf-8", $"VkusnoITochka_Sales_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }
}
