using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Helpers;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    public class HashtagController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HashtagController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Hashtag/Index?tag=travel
        [HttpGet]
        public async Task<IActionResult> Index(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) return RedirectToAction("Index", "Home");

            var currentUserId = _userManager.GetUserId(User);

            // Content.Contains is translated to a SQL LIKE, so this filters at the DB level;
            // exact hashtag matching is refined in memory afterwards.
            var candidatePosts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.Content.Contains("#" + tag))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var posts = candidatePosts
                .Where(p => PostViewModelMapper.ExtractHashtags(p.Content)
                    .Any(h => h.Equals(tag, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            var savedIds = currentUserId == null
                ? new HashSet<int>()
                : (await _context.SavedPosts.Where(s => s.UserId == currentUserId).Select(s => s.PostId).ToListAsync()).ToHashSet();

            ViewBag.Tag = tag;
            var model = PostViewModelMapper.ToViewModels(posts, currentUserId, savedIds);
            return View(model);
        }
    }
}
