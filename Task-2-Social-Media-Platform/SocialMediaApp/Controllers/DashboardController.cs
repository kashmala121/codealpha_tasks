using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Helpers;
using SocialMediaApp.Models;
using SocialMediaApp.Models.ViewModels;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Dashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            var recentPosts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            var savedIds = currentUserId == null
                ? new HashSet<int>()
                : (await _context.SavedPosts.Where(s => s.UserId == currentUserId).Select(s => s.PostId).ToListAsync()).ToHashSet();

            var model = new DashboardViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalPosts = await _context.Posts.CountAsync(),
                TotalComments = await _context.Comments.CountAsync(),
                TotalLikes = await _context.Likes.CountAsync(),
                TotalFollows = await _context.Follows.CountAsync(),
                RecentPosts = PostViewModelMapper.ToViewModels(recentPosts, currentUserId, savedIds)
            };

            return View(model);
        }
    }
}
