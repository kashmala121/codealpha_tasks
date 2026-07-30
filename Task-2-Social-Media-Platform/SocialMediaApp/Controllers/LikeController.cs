using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class LikeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LikeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /Like/Toggle/5  -> likes if not liked, unlikes if already liked
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int postId, string? returnUrl = null)
        {
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) return NotFound();

            var userId = _userManager.GetUserId(User)!;

            var existingLike = await _context.Likes
                .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

            if (existingLike != null)
            {
                // Unlike
                _context.Likes.Remove(existingLike);
            }
            else
            {
                // Like - the unique index on (PostId, UserId) prevents duplicate likes
                _context.Likes.Add(new Like
                {
                    PostId = postId,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                });

                // Notify the post owner (skip self-notifications)
                if (post.UserId != userId)
                {
                    var actor = await _userManager.FindByIdAsync(userId);
                    _context.Notifications.Add(new Notification
                    {
                        RecipientId = post.UserId,
                        ActorId = userId,
                        Type = NotificationType.Like,
                        PostId = post.Id,
                        Message = $"{actor?.UserName} liked your post.",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
