using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages;

public class IndexModel : PageModel
{
    private readonly MenuAndStockService _service;

    public IndexModel(MenuAndStockService service)
    {
        _service = service;
    }

    public List<Restaurant> Restaurants { get; set; } = [];
    public List<MenuCategory> Categories { get; set; } = [];
    public List<MenuItemModel> MenuItems { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public int SelectedRestaurantId { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        SelectedRestaurantId = HttpContext.Session.GetSelectedRestaurantId();
        Restaurants = await _service.GetRestaurantsAsync();
        Categories = await _service.GetCategoriesAsync();
        MenuItems = await _service.GetMenuItemsAsync(CategoryId, onlyAvailable: true);
    }

    public IActionResult OnPostSelectRestaurant(int restaurantId)
    {
        HttpContext.Session.SetSelectedRestaurantId(restaurantId);
        return RedirectToPage("/Index", new { categoryId = CategoryId });
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int menuItemId, int? categoryId)
    {
        var items = await _service.GetMenuItemsAsync(onlyAvailable: true);
        var item = items.FirstOrDefault(m => m.MenuItemId == menuItemId);
        if (item is not null)
        {
            var cart = HttpContext.Session.GetCart();
            var existing = cart.FirstOrDefault(c => c.MenuItemId == menuItemId);
            if (existing is not null)
                existing.Quantity += 1;
            else
                cart.Add(new CartItem { MenuItemId = item.MenuItemId, ItemName = item.ItemName, Price = item.Price, Quantity = 1 });

            HttpContext.Session.SaveCart(cart);
            StatusMessage = $"Добавлено в корзину: {item.ItemName}";
        }
        return RedirectToPage("/Index", new { categoryId });
    }
}
