using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;

namespace SocialMediaApp.ViewComponents
{
    public class SuggestedUsersViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SuggestedUsersViewComponent(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 5)
        {
            var currentUserId = _userManager.GetUserId(HttpContext.User);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return View(new List<SuggestedUser>());
            }

            var followingIds = await _context.Follows
                .Where(f => f.FollowerId == currentUserId)
                .Select(f => f.FollowingId)
                .ToListAsync();

            followingIds.Add(currentUserId); // exclude self too

            var candidates = await _context.Users
                .Include(u => u.Profile)
                .Where(u => !followingIds.Contains(u.Id))
                .OrderByDescending(u => u.Posts.Count)
                .Take(count)
                .ToListAsync();

            var suggestions = candidates.Select(u => new SuggestedUser
            {
                UserId = u.Id,
                UserName = u.UserName ?? string.Empty,
                FullName = u.FullName,
                ProfilePicturePath = u.Profile?.ProfilePicturePath,
                FollowersCount = _context.Follows.Count(f => f.FollowingId == u.Id)
            }).ToList();

            return View(suggestions);
        }
    }

    public class SuggestedUser
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePicturePath { get; set; }
        public int FollowersCount { get; set; }
    }
}
