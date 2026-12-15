using System.Text.Json;
using VkusnoITochka.Web.Models;

namespace VkusnoITochka.Web.Services;

public static class CartSessionExtensions
{
    private const string CartKey = "Vkusno_Cart";
    private const string RestaurantKey = "Vkusno_RestaurantId";

    public static List<CartItem> GetCart(this ISession session)
    {
        var json = session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? []
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? [];
    }

    public static void SaveCart(this ISession session, List<CartItem> cart)
    {
        session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }

    public static int GetSelectedRestaurantId(this ISession session)
    {
        return session.GetInt32(RestaurantKey) ?? 1;
    }

    public static void SetSelectedRestaurantId(this ISession session, int restaurantId)
    {
        session.SetInt32(RestaurantKey, restaurantId);
    }
}
