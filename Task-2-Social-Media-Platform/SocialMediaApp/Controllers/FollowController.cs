using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class FollowController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FollowController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /Follow/Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(string targetUserId, string? returnUserName = null)
        {
            var currentUserId = _userManager.GetUserId(User)!;

            // A user cannot follow themselves
            if (currentUserId == targetUserId)
            {
                TempData["ErrorMessage"] = "You cannot follow yourself.";
                return RedirectToAction("Index", "Profile", new { userName = returnUserName });
            }

            var targetUserExists = await _context.Users.AnyAsync(u => u.Id == targetUserId);
            if (!targetUserExists) return NotFound();

            var existingFollow = await _context.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowingId == targetUserId);

            if (existingFollow != null)
            {
                // Unfollow
                _context.Follows.Remove(existingFollow);
            }
            else
            {
                // Follow - unique index on (FollowerId, FollowingId) prevents duplicates
                _context.Follows.Add(new Follow
                {
                    FollowerId = currentUserId,
                    FollowingId = targetUserId,
                    CreatedAt = DateTime.UtcNow
                });

                var actor = await _userManager.FindByIdAsync(currentUserId);
                _context.Notifications.Add(new Notification
                {
                    RecipientId = targetUserId,
                    ActorId = currentUserId,
                    Type = NotificationType.Follow,
                    Message = $"{actor?.UserName} started following you.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Profile", new { userName = returnUserName });
        }
    }
}
