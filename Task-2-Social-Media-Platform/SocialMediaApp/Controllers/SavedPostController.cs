using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Helpers;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class SavedPostController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SavedPostController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /SavedPost/Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int postId, string? returnUrl = null)
        {
            var postExists = await _context.Posts.AnyAsync(p => p.Id == postId);
            if (!postExists) return NotFound();

            var userId = _userManager.GetUserId(User)!;

            var existing = await _context.SavedPosts
                .FirstOrDefaultAsync(s => s.PostId == postId && s.UserId == userId);

            if (existing != null)
            {
                _context.SavedPosts.Remove(existing);
            }
            else
            {
                // Unique index on (UserId, PostId) prevents duplicate saves
                _context.SavedPosts.Add(new SavedPost
                {
                    PostId = postId,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /SavedPost/Index -> the current user's saved posts
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;

            var savedPostIds = await _context.SavedPosts
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => s.PostId)
                .ToListAsync();

            var posts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => savedPostIds.Contains(p.Id))
                .ToListAsync();

            // Preserve saved order (most recently saved first)
            var ordered = savedPostIds
                .Select(id => posts.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .Select(p => p!)
                .ToList();

            var savedIdSet = savedPostIds.ToHashSet();
            var model = PostViewModelMapper.ToViewModels(ordered, userId, savedIdSet);

            return View(model);
        }
    }
}
