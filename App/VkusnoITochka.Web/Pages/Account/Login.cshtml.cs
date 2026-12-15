using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VkusnoITochka.Web.Services;

namespace VkusnoITochka.Web.Pages.Account;

public class LoginModel : PageModel
{
    private readonly AuthService _auth;

    public LoginModel(AuthService auth)
    {
        _auth = auth;
    }

    [BindProperty]
    public string Login { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        return await SignInInternalAsync(Login, Password);
    }

    public async Task<IActionResult> OnPostDemoAsync(string login)
    {
        return await SignInInternalAsync(login, "123456");
    }

    private async Task<IActionResult> SignInInternalAsync(string login, string password)
    {
        var user = await _auth.ValidateUserAsync(login, password);
        if (user is null)
        {
            ErrorMessage = "Неверный логин или пароль.";
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Login),
            new(ClaimTypes.Role, user.Role),
            new("FullName", user.FullName)
        };
        if (user.RestaurantId.HasValue)
            claims.Add(new("RestaurantId", user.RestaurantId.Value.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return user.Role switch
        {
            "Cashier" => RedirectToPage("/Cashier/Orders"),
            "Manager" => RedirectToPage("/Manager/Index"),
            "Analyst" => RedirectToPage("/Analytics/Index"),
            _ => RedirectToPage("/Index")
        };
    }
}
