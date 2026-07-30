using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Helpers;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private const int PageSize = 8;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: / -> Home feed, latest posts first (first page only; rest loads via infinite scroll)
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            var posts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .Take(PageSize)
                .ToListAsync();

            var savedIds = await GetSavedPostIdsAsync(currentUserId);
            var viewModel = PostViewModelMapper.ToViewModels(posts, currentUserId, savedIds);

            ViewBag.NextPage = 2;
            ViewBag.HasMore = posts.Count == PageSize;

            return View(viewModel);
        }

        // GET: /Home/LoadMore?page=2 -> returns a partial of the next page of posts, used by infinite scroll JS
        [HttpGet]
        public async Task<IActionResult> LoadMore(int page = 2)
        {
            if (page < 1) page = 1;
            var currentUserId = _userManager.GetUserId(User);

            var posts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var savedIds = await GetSavedPostIdsAsync(currentUserId);
            var viewModel = PostViewModelMapper.ToViewModels(posts, currentUserId, savedIds);

            ViewBag.NextPage = page + 1;
            ViewBag.HasMore = posts.Count == PageSize;

            return PartialView("_PostsPartial", viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        private async Task<HashSet<int>> GetSavedPostIdsAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId)) return new HashSet<int>();
            var ids = await _context.SavedPosts.Where(s => s.UserId == userId).Select(s => s.PostId).ToListAsync();
            return ids.ToHashSet();
        }
    }
}
