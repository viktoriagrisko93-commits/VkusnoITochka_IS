using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages;

public class CartModel : PageModel
{
    private readonly MenuAndStockService _menuService;
    private readonly OrderService _orderService;

    public CartModel(MenuAndStockService menuService, OrderService orderService)
    {
        _menuService = menuService;
        _orderService = orderService;
    }

    public List<CartItem> CartItems { get; set; } = [];
    public List<Restaurant> Restaurants { get; set; } = [];

    [BindProperty]
    public int RestaurantId { get; set; }

    [BindProperty]
    public string OrderChannel { get; set; } = "В зале";

    [BindProperty]
    public string PaymentMethod { get; set; } = "Банковская карта";

    public string? ResultMessage { get; set; }
    public bool IsSuccess { get; set; }
    public List<string> LowStockWarnings { get; set; } = [];

    public async Task OnGetAsync()
    {
        CartItems = HttpContext.Session.GetCart();
        Restaurants = await _menuService.GetRestaurantsAsync();
        RestaurantId = HttpContext.Session.GetSelectedRestaurantId();
    }

    public IActionResult OnPostChangeQty(int menuItemId, int delta)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(c => c.MenuItemId == menuItemId);
        if (item is not null)
        {
            item.Quantity += delta;
            if (item.Quantity <= 0)
                cart.Remove(item);
            HttpContext.Session.SaveCart(cart);
        }
        return RedirectToPage();
    }

    public IActionResult OnPostRemove(int menuItemId)
    {
        var cart = HttpContext.Session.GetCart();
        cart.RemoveAll(c => c.MenuItemId == menuItemId);
        HttpContext.Session.SaveCart(cart);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCheckoutAsync()
    {
        CartItems = HttpContext.Session.GetCart();
        Restaurants = await _menuService.GetRestaurantsAsync();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return RedirectToPage("/Account/Login");

        HttpContext.Session.SetSelectedRestaurantId(RestaurantId);
        var result = await _orderService.PlaceOrderAsync(RestaurantId, userId, OrderChannel, PaymentMethod, CartItems);

        IsSuccess = result.Success;
        ResultMessage = result.Message;
        LowStockWarnings = result.LowStockWarnings;

        if (result.Success)
        {
            HttpContext.Session.SaveCart([]);
            CartItems = [];
        }

        return Page();
    }
}
