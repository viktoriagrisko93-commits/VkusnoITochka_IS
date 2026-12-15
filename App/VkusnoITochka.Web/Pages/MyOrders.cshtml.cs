using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Models;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages;

[Authorize]
public class MyOrdersModel : PageModel
{
    private readonly OrderService _orderService;

    public MyOrdersModel(OrderService orderService)
    {
        _orderService = orderService;
    }

    public List<OrderModel> Orders { get; set; } = [];

    public async Task OnGetAsync()
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            Orders = await _orderService.GetCustomerOrdersAsync(userId);
        }
    }
}
