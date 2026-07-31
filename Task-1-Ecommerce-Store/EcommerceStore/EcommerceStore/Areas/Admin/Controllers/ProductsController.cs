using EcommerceStore.Data;
using EcommerceStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace EcommerceStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env, ILogger<ProductsController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // GET: /Admin/Products
        public async Task<IActionResult> Index(string? search, bool showInactive = false)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            // Deleted products are soft-deleted (IsActive = false) so order history stays valid.
            // Hide them from the default list — admin can tick "Show inactive" to review/restore them.
            if (!showInactive)
                query = query.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.SKU.Contains(search));

            var products = await query.OrderByDescending(p => p.CreatedOn).ToListAsync();
            ViewBag.Search = search;
            ViewBag.ShowInactive = showInactive;
            return View(products);
        }

        // GET: /Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            return View(new Product());
        }

        // POST: /Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            ModelState.Remove(nameof(Product.Slug));   // Generated server-side
            ModelState.Remove(nameof(Product.ImageUrl)); // Set from upload or default

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                return View(product);
            }

            product.Slug = await GenerateUniqueSlugAsync(product.Name);
            product.ImageUrl = await SaveImageAsync(imageFile) ?? "/images/products/placeholder.png";
            product.CreatedOn = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin created product {ProductId} - {Name}", product.ProductId, product.Name);
            TempData["SuccessMessage"] = $"Product '{product.Name}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Products/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            return View(product);
        }

        // POST: /Admin/Products/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.ProductId) return NotFound();

            ModelState.Remove(nameof(Product.Slug));
            ModelState.Remove(nameof(Product.ImageUrl));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                return View(product);
            }

            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Slug = await GenerateUniqueSlugAsync(product.Name, id);
            existing.Description = product.Description;
            existing.ShortDescription = product.ShortDescription;
            existing.Price = product.Price;
            existing.CompareAtPrice = product.CompareAtPrice;
            existing.StockQuantity = product.StockQuantity;
            existing.SKU = product.SKU;
            existing.CategoryId = product.CategoryId;
            existing.IsFeatured = product.IsFeatured;
            existing.IsBestSeller = product.IsBestSeller;
            existing.IsNewArrival = product.IsNewArrival;
            existing.IsActive = product.IsActive;
            existing.UpdatedOn = DateTime.UtcNow;

            var savedImage = await SaveImageAsync(imageFile);
            if (savedImage != null) existing.ImageUrl = savedImage;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated product {ProductId}", id);
            TempData["SuccessMessage"] = $"Product '{existing.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Products/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Soft delete: keeps historical OrderItems intact, avoids FK constraint issues
            product.IsActive = false;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin soft-deleted product {ProductId}", id);
            TempData["SuccessMessage"] = $"Product '{product.Name}' has been removed.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Products/Restore/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.IsActive = true;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin restored product {ProductId}", id);
            TempData["SuccessMessage"] = $"Product '{product.Name}' has been restored.";
            return RedirectToAction(nameof(Index), new { showInactive = true });
        }

        // ---------------- Helpers ----------------

        private async Task<string> GenerateUniqueSlugAsync(string name, int? excludeId = null)
        {
            var baseSlug = Slugify(name);
            var slug = baseSlug;
            var suffix = 1;

            while (await _context.Products.AnyAsync(p =>
                       p.Slug == slug && (!excludeId.HasValue || p.ProductId != excludeId.Value)))
            {
                suffix++;
                slug = $"{baseSlug}-{suffix}";
            }
            return slug;
        }

        private static string Slugify(string input)
        {
            var lowered = input.ToLowerInvariant().Trim();
            var noSpecial = Regex.Replace(lowered, @"[^a-z0-9\s-]", "");
            var collapsed = Regex.Replace(noSpecial, @"\s+", "-");
            return Regex.Replace(collapsed, @"-+", "-").Trim('-');
        }

        /// <summary>Saves an uploaded image under wwwroot/images/products and returns its relative URL, or null if no file was provided.</summary>
        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                ModelState.AddModelError(string.Empty, "Only JPG, PNG, and WEBP images are allowed.");
                return null;
            }

            if (file.Length > 5 * 1024 * 1024) // 5 MB limit
            {
                ModelState.AddModelError(string.Empty, "Image must be smaller than 5MB.");
                return null;
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/products/{fileName}";
        }
    }
}
