using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /Comment/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int postId, string content)
        {
            if (string.IsNullOrWhiteSpace(content) || content.Length > 500)
            {
                TempData["ErrorMessage"] = "Comment must be between 1 and 500 characters.";
                return RedirectToAction("Details", "Post", new { id = postId });
            }

            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) return NotFound();

            var userId = _userManager.GetUserId(User)!;

            _context.Comments.Add(new Comment
            {
                PostId = postId,
                UserId = userId,
                Content = content.Trim(),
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
                    Type = NotificationType.Comment,
                    PostId = post.Id,
                    Message = $"{actor?.UserName} commented on your post.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Post", new { id = postId });
        }

        // POST: /Comment/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string content)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (comment.UserId != userId) return Forbid();

            if (string.IsNullOrWhiteSpace(content) || content.Length > 500)
            {
                TempData["ErrorMessage"] = "Comment must be between 1 and 500 characters.";
                return RedirectToAction("Details", "Post", new { id = comment.PostId });
            }

            comment.Content = content.Trim();
            comment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Post", new { id = comment.PostId });
        }

        // POST: /Comment/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (comment.UserId != userId) return Forbid();

            var postId = comment.PostId;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Post", new { id = postId });
        }
    }
}
