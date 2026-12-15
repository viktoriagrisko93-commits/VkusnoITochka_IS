using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages.Cashier;

[Authorize(Roles = "Cashier,Manager")]
public class OrdersModel : PageModel
{
    private readonly OrderService _orderService;

    public OrdersModel(OrderService orderService)
    {
        _orderService = orderService;
    }

    public List<OrderModel> Orders { get; set; } = [];

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        int? restaurantId = int.TryParse(User.FindFirst("RestaurantId")?.Value, out var rid) ? rid : null;
        Orders = await _orderService.GetRestaurantOrdersAsync(restaurantId);
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(int orderId, string status)
    {
        await _orderService.UpdateOrderStatusAsync(orderId, status);
        Message = $"Статус заказа №{orderId} изменён на «{status}».";
        return RedirectToPage();
    }
}
