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
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(categories);
        }

        public IActionResult Create() => View(new Category());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            ModelState.Remove(nameof(Category.Slug));

            if (!ModelState.IsValid) return View(category);

            category.Slug = await GenerateUniqueSlugAsync(category.Name);
            category.CreatedOn = DateTime.UtcNow;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category '{category.Name}' created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.CategoryId) return NotFound();
            ModelState.Remove(nameof(Category.Slug));

            if (!ModelState.IsValid) return View(category);

            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = category.Name;
            existing.Slug = await GenerateUniqueSlugAsync(category.Name, id);
            existing.Description = category.Description;
            existing.ImageUrl = category.ImageUrl;
            existing.IsActive = category.IsActive;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Category '{existing.Name}' updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                // Soft-deactivate instead of a hard delete so existing products keep a valid FK
                category.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Category '{category.Name}' deactivated (it still has products).";
            }
            else
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Category '{category.Name}' deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> GenerateUniqueSlugAsync(string name, int? excludeId = null)
        {
            var baseSlug = Slugify(name);
            var slug = baseSlug;
            var suffix = 1;
            while (await _context.Categories.AnyAsync(c =>
                       c.Slug == slug && (!excludeId.HasValue || c.CategoryId != excludeId.Value)))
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
    }
}
