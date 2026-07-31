using EcommerceStore.Data;
using EcommerceStore.Helpers;
using EcommerceStore.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EcommerceStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CartController> _logger;

        public CartController(ApplicationDbContext context, IConfiguration configuration, ILogger<CartController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var model = await BuildCartViewModelAsync();
            return View(model);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || !product.IsActive)
            {
                TempData["ErrorMessage"] = "This product is no longer available.";
                return RedirectToAction("Index", "Shop");
            }

            if (quantity < 1) quantity = 1;

            var cart = SessionCartHelper.GetCart(HttpContext.Session);
            var currentQty = cart.TryGetValue(productId, out var existingQty) ? existingQty : 0;
            var newQty = Math.Min(currentQty + quantity, Math.Max(product.StockQuantity, 1));

            if (product.StockQuantity < 1)
            {
                TempData["ErrorMessage"] = $"'{product.Name}' is out of stock.";
                return RedirectToAction(nameof(Index));
            }

            cart[productId] = newQty;
            SessionCartHelper.SaveCart(HttpContext.Session, cart);

            TempData["SuccessMessage"] = $"'{product.Name}' added to cart.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var cart = SessionCartHelper.GetCart(HttpContext.Session);

            if (quantity < 1)
            {
                cart.Remove(productId);
            }
            else
            {
                var product = await _context.Products.FindAsync(productId);
                cart[productId] = product != null ? Math.Min(quantity, Math.Max(product.StockQuantity, 1)) : quantity;
            }

            SessionCartHelper.SaveCart(HttpContext.Session, cart);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = SessionCartHelper.GetCart(HttpContext.Session);
            cart.Remove(productId);
            SessionCartHelper.SaveCart(HttpContext.Session, cart);

            TempData["SuccessMessage"] = "Item removed from cart.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            SessionCartHelper.ClearCart(HttpContext.Session);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Builds the full CartViewModel (with live prices/stock) from the session cart dictionary.</summary>
        private async Task<CartViewModel> BuildCartViewModelAsync()
        {
            var taxRate = _configuration.GetValue<decimal>("StoreSettings:TaxRatePercentage", 8.0m) / 100m;
            var flatShipping = _configuration.GetValue<decimal>("StoreSettings:FlatShippingCharge", 5.99m);
            var freeShippingThreshold = _configuration.GetValue<decimal>("StoreSettings:FreeShippingThreshold", 75.00m);

            var model = new CartViewModel
            {
                TaxRate = taxRate,
                FlatShippingCharge = flatShipping,
                FreeShippingThreshold = freeShippingThreshold
            };

            var cart = SessionCartHelper.GetCart(HttpContext.Session);
            if (cart.Count == 0) return model;

            var productIds = cart.Keys.ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId) && p.IsActive)
                .ToListAsync();

            model.Items = products.Select(p => new CartItemViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                ProductSlug = p.Slug,
                ImageUrl = p.ImageUrl,
                UnitPrice = p.Price,
                Quantity = cart[p.ProductId],
                AvailableStock = p.StockQuantity
            }).ToList();

            return model;
        }
    }
}
