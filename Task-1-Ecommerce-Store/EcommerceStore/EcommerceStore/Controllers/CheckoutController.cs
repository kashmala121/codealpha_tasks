using EcommerceStore.Data;
using EcommerceStore.Helpers;
using EcommerceStore.Models;
using EcommerceStore.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Controllers
{
    [Authorize] // Must be logged in to check out — order needs a UserId
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            ILogger<CheckoutController> logger)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _logger = logger;
        }

        // GET: /Checkout
        public async Task<IActionResult> Index()
        {
            var cart = await BuildCartViewModelAsync();
            if (cart.IsEmpty)
            {
                TempData["ErrorMessage"] = "Your cart is empty. Add some products before checking out.";
                return RedirectToAction("Index", "Cart");
            }

            var user = await _userManager.GetUserAsync(User);

            var model = new CheckoutViewModel
            {
                FullName = user?.FullName ?? string.Empty,
                Email = user?.Email ?? string.Empty,
                Phone = user?.PhoneNumber ?? string.Empty,
                ShippingAddress = user?.Address ?? string.Empty,
                City = user?.City ?? string.Empty,
                State = user?.State ?? string.Empty,
                PostalCode = user?.PostalCode ?? string.Empty,
                Country = user?.Country ?? string.Empty,
                Cart = cart
            };

            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = await BuildCartViewModelAsync();

            if (cart.IsEmpty)
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                model.Cart = cart;
                return View("Index", model);
            }

            var userId = _userManager.GetUserId(User)
                ?? throw new InvalidOperationException("User must be logged in to place an order.");

            // A DB transaction guarantees the order, its items, the payment record, and the
            // stock decrements all succeed together or all roll back together.
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Re-validate stock at the moment of purchase
                foreach (var item in cart.Items)
                {
                    var p = await _context.Products.FindAsync(item.ProductId);
                    if (p == null || !p.IsActive)
                        throw new InvalidOperationException($"'{item.ProductName}' is no longer available.");
                    if (p.StockQuantity < item.Quantity)
                        throw new InvalidOperationException($"Only {p.StockQuantity} unit(s) of '{p.Name}' left in stock.");
                }

                var order = new Order
                {
                    OrderNumber = await GenerateOrderNumberAsync(),
                    UserId = userId,
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    ShippingAddress = model.ShippingAddress,
                    City = model.City,
                    State = model.State,
                    PostalCode = model.PostalCode,
                    Country = model.Country,
                    PaymentMethod = model.PaymentMethod,
                    Notes = model.Notes,
                    SubTotal = cart.SubTotal,
                    TaxAmount = cart.TaxAmount,
                    ShippingCharge = cart.ShippingCharge,
                    GrandTotal = cart.GrandTotal,
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.UtcNow
                };

                foreach (var item in cart.Items)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        ProductImageUrl = item.ImageUrl,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity
                    });

                    var product = await _context.Products.FindAsync(item.ProductId);
                    product!.StockQuantity -= item.Quantity; // Deduct stock
                }

                order.Payment = new Payment
                {
                    Amount = order.GrandTotal,
                    PaymentMethod = model.PaymentMethod,
                    Status = model.PaymentMethod == "Cash on Delivery" ? PaymentStatus.Pending : PaymentStatus.Completed,
                    TransactionReference = model.PaymentMethod != "Cash on Delivery"
                        ? $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}"
                        : null
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Only clear the cart after the order is safely committed
                SessionCartHelper.ClearCart(HttpContext.Session);

                _logger.LogInformation("Order {OrderNumber} placed by {UserId}, total {Total:C}",
                    order.OrderNumber, userId, order.GrandTotal);

                return RedirectToAction("Success", "Order", new { orderNumber = order.OrderNumber });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Order placement failed for user {UserId}", userId);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Index", "Cart");
            }
        }

        private async Task<string> GenerateOrderNumberAsync()
        {
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            var todaysCount = await _context.Orders.CountAsync(o => o.OrderNumber.StartsWith($"ORD-{datePart}"));
            return $"ORD-{datePart}-{(todaysCount + 1):D4}";
        }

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
