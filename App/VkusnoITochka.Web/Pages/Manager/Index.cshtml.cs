using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages.Manager;

[Authorize(Roles = "Manager")]
public class IndexModel : PageModel
{
    private readonly MenuAndStockService _service;

    public IndexModel(MenuAndStockService service)
    {
        _service = service;
    }

    [BindProperty(SupportsGet = true)]
    public int RestaurantId { get; set; } = 1;

    public List<Restaurant> Restaurants { get; set; } = [];
    public List<MenuCategory> Categories { get; set; } = [];
    public List<MenuItemModel> MenuItems { get; set; } = [];
    public List<IngredientModel> Ingredients { get; set; } = [];
    public List<SupplierModel> Suppliers { get; set; } = [];
    public List<RestaurantStockModel> Stock { get; set; } = [];
    public List<RecipeItemModel> Recipes { get; set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public bool IsError { get; set; }

    public async Task OnGetAsync()
    {
        if (RestaurantId <= 0)
            RestaurantId = int.TryParse(User.FindFirst("RestaurantId")?.Value, out var rid) ? rid : 1;

        Restaurants = await _service.GetRestaurantsAsync();
        Categories = await _service.GetCategoriesAsync();
        MenuItems = await _service.GetMenuItemsAsync(onlyAvailable: false);
        Ingredients = await _service.GetIngredientsAsync();
        Suppliers = await _service.GetSuppliersAsync();
        Stock = await _service.GetRestaurantStockAsync(RestaurantId);
        Recipes = await _service.GetRecipesAsync();
    }

    public async Task<IActionResult> OnPostStockOperationAsync(int restaurantId, int ingredientId, int? supplierId, string movementType, decimal quantity)
    {
        var (ok, msg) = await _service.RegisterSupplyOrWriteOffAsync(
            restaurantId,
            ingredientId,
            movementType == "Поставка" ? supplierId : null,
            movementType,
            quantity);
        IsError = !ok;
        StatusMessage = msg;
        return RedirectToPage(new { restaurantId });
    }

    public async Task<IActionResult> OnPostAddMenuItemAsync(int restaurantId, int categoryId, string itemName, string description, decimal price, int calories)
    {
        await _service.AddMenuItemAsync(categoryId, itemName, description, price, calories);
        IsError = false;
        StatusMessage = $"Блюдо «{itemName}» добавлено в меню.";
        return RedirectToPage(new { restaurantId });
    }

    public async Task<IActionResult> OnPostToggleItemAsync(int restaurantId, int menuItemId)
    {
        await _service.ToggleMenuItemAvailabilityAsync(menuItemId);
        IsError = false;
        StatusMessage = "Статус доступности блюда обновлён.";
        return RedirectToPage(new { restaurantId });
    }

    public async Task<IActionResult> OnPostUpsertRecipeAsync(int restaurantId, int menuItemId, int ingredientId, decimal quantityPerPortion)
    {
        await _service.UpsertRecipeAsync(menuItemId, ingredientId, quantityPerPortion);
        IsError = false;
        StatusMessage = "Технологическая карта обновлена.";
        return RedirectToPage(new { restaurantId });
    }
}
