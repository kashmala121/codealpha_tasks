using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace EcommerceStore.Helpers
{
    /// <summary>
    /// Tiny static helper around ASP.NET Core Session for the shopping cart.
    /// Cart is stored as a JSON dictionary: { "ProductId": Quantity }.
    /// Works for both guests and logged-in users (kept simple on purpose —
    /// no separate cart tables/service layer).
    /// </summary>
    public static class SessionCartHelper
    {
        private const string CartKey = "ShoppingCart";

        public static Dictionary<int, int> GetCart(ISession session)
        {
            var json = session.GetString(CartKey);
            return string.IsNullOrEmpty(json)
                ? new Dictionary<int, int>()
                : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }

        public static void SaveCart(ISession session, Dictionary<int, int> cart) =>
            session.SetString(CartKey, JsonSerializer.Serialize(cart));

        public static void ClearCart(ISession session) => session.Remove(CartKey);

        public static int GetTotalItemCount(ISession session) => GetCart(session).Values.Sum();
    }
}
