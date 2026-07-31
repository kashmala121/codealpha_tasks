using EcommerceStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /
        public async Task<IActionResult> Index()
        {
            // Simple direct queries — no repository layer, straight from DbContext
            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.IsFeatured)
                .Take(8)
                .ToListAsync();

            var bestSellers = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.IsBestSeller)
                .Take(8)
                .ToListAsync();

            var newArrivals = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.IsNewArrival)
                .OrderByDescending(p => p.CreatedOn)
                .Take(8)
                .ToListAsync();

            var specialOffers = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.CompareAtPrice != null && p.CompareAtPrice > p.Price)
                .Take(4)
                .ToListAsync();

            var categories = await _context.Categories
                .Include(c => c.Products)
                .Where(c => c.IsActive)
                .Take(6)
                .ToListAsync();

            var testimonials = await _context.Testimonials
                .Where(t => t.IsActive)
                .ToListAsync();

            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.BestSellers = bestSellers;
            ViewBag.NewArrivals = newArrivals;
            ViewBag.SpecialOffers = specialOffers;
            ViewBag.Categories = categories;
            ViewBag.Testimonials = testimonials;

            return View();
        }

        public IActionResult Privacy() => View();

        public IActionResult About() => View();

        [HttpGet]
        public IActionResult Contact() => View(new Models.ContactMessage());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(Models.ContactMessage model)
        {
            if (!ModelState.IsValid) return View(model);

            model.SentOn = DateTime.UtcNow;
            _context.ContactMessages.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thanks for reaching out! We'll get back to you shortly.";
            return RedirectToAction(nameof(Contact));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (!string.IsNullOrWhiteSpace(email) &&
                !await _context.NewsletterSubscribers.AnyAsync(n => n.Email == email))
            {
                _context.NewsletterSubscribers.Add(new Models.NewsletterSubscriber { Email = email });
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "You're subscribed! Watch your inbox for exclusive offers.";
            }
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();

        [Route("/Home/StatusCode/{code:int}")]
        public IActionResult StatusCode(int code)
        {
            if (code == 404) return View("NotFound");
            return View("Error");
        }
    }
}
