using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;
using SocialMediaApp.Models.ViewModels;

namespace SocialMediaApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private const long MaxImageSizeBytes = 8 * 1024 * 1024; // 8 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public PostController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Post/Create
        [HttpGet]
        public IActionResult Create() => View(new CreatePostViewModel());

        // POST: /Post/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePostViewModel model)
        {
            if (model.Image != null)
            {
                var ext = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    ModelState.AddModelError(nameof(model.Image), "Only image files (jpg, jpeg, png, gif, webp) are allowed.");
                else if (model.Image.Length > MaxImageSizeBytes)
                    ModelState.AddModelError(nameof(model.Image), "Image must be smaller than 8 MB.");
            }

            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User)!;

            var post = new Post
            {
                UserId = userId,
                Content = model.Content,
                CreatedAt = DateTime.UtcNow
            };

            if (model.Image != null)
            {
                post.ImagePath = await SaveImageAsync(model.Image);
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            // Notify followers that this user has a new post
            var actor = await _userManager.FindByIdAsync(userId);
            var followerIds = await _context.Follows
                .Where(f => f.FollowingId == userId)
                .Select(f => f.FollowerId)
                .ToListAsync();

            foreach (var followerId in followerIds)
            {
                _context.Notifications.Add(new Notification
                {
                    RecipientId = followerId,
                    ActorId = userId,
                    Type = NotificationType.NewPost,
                    PostId = post.Id,
                    Message = $"{actor?.UserName} shared a new post.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (followerIds.Count > 0) await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Post created successfully.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Post/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();
            if (post.UserId != userId) return Forbid();

            var model = new EditPostViewModel
            {
                Id = post.Id,
                Content = post.Content,
                ExistingImagePath = post.ImagePath
            };

            return View(model);
        }

        // POST: /Post/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPostViewModel model)
        {
            if (id != model.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();
            if (post.UserId != userId) return Forbid();

            if (model.Image != null)
            {
                var ext = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    ModelState.AddModelError(nameof(model.Image), "Only image files (jpg, jpeg, png, gif, webp) are allowed.");
                else if (model.Image.Length > MaxImageSizeBytes)
                    ModelState.AddModelError(nameof(model.Image), "Image must be smaller than 8 MB.");
            }

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = post.ImagePath;
                return View(model);
            }

            post.Content = model.Content;
            post.UpdatedAt = DateTime.UtcNow;

            if (model.Image != null)
            {
                post.ImagePath = await SaveImageAsync(model.Image);
            }
            else if (model.RemoveImage)
            {
                post.ImagePath = null;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Post updated successfully.";
            return RedirectToAction("Details", new { id = post.Id });
        }

        // POST: /Post/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();
            if (post.UserId != userId) return Forbid();

            // SavedPost/Notification -> Post use Restrict (not Cascade) to avoid SQL Server's
            // "multiple cascade paths" error (both are already reachable via a cascade from
            // ApplicationUser). Clean them up manually before removing the post itself.
            var relatedSaves = await _context.SavedPosts.Where(s => s.PostId == id).ToListAsync();
            var relatedNotifications = await _context.Notifications.Where(n => n.PostId == id).ToListAsync();
            _context.SavedPosts.RemoveRange(relatedSaves);
            _context.Notifications.RemoveRange(relatedNotifications);

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Post deleted successfully.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Post/Details/5
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = _userManager.GetUserId(User);

            var post = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                        .ThenInclude(u => u!.Profile)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();

            var isSaved = currentUserId != null &&
                await _context.SavedPosts.AnyAsync(s => s.PostId == post.Id && s.UserId == currentUserId);

            var model = new PostViewModel
            {
                Id = post.Id,
                UserId = post.UserId,
                UserName = post.User!.UserName ?? string.Empty,
                FullName = post.User.FullName,
                ProfilePicturePath = post.User.Profile?.ProfilePicturePath,
                Content = post.Content,
                ImagePath = post.ImagePath,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                LikeCount = post.Likes.Count,
                CommentCount = post.Comments.Count,
                IsLikedByCurrentUser = currentUserId != null && post.Likes.Any(l => l.UserId == currentUserId),
                IsOwnPost = currentUserId == post.UserId,
                IsSavedByCurrentUser = isSaved,
                Comments = post.Comments.OrderBy(c => c.CreatedAt).Select(c => new CommentViewModel
                {
                    Id = c.Id,
                    PostId = c.PostId,
                    UserId = c.UserId,
                    UserName = c.User!.UserName ?? string.Empty,
                    ProfilePicturePath = c.User.Profile?.ProfilePicturePath,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    IsOwnComment = currentUserId == c.UserId
                }).ToList()
            };

            return View(model);
        }

        // GET: /Post/UserPosts/{userName}
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> UserPosts(string userName)
        {
            var currentUserId = _userManager.GetUserId(User);
            var targetUser = await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.UserName == userName);
            if (targetUser == null) return NotFound();

            var posts = await _context.Posts
                .Where(p => p.UserId == targetUser.Id)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var savedIds = currentUserId == null
                ? new HashSet<int>()
                : (await _context.SavedPosts.Where(s => s.UserId == currentUserId).Select(s => s.PostId).ToListAsync()).ToHashSet();

            var model = posts.Select(p => new PostViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = targetUser.UserName ?? string.Empty,
                FullName = targetUser.FullName,
                ProfilePicturePath = targetUser.Profile?.ProfilePicturePath,
                Content = p.Content,
                ImagePath = p.ImagePath,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                LikeCount = p.Likes.Count,
                CommentCount = p.Comments.Count,
                IsLikedByCurrentUser = currentUserId != null && p.Likes.Any(l => l.UserId == currentUserId),
                IsOwnPost = currentUserId == p.UserId,
                IsSavedByCurrentUser = savedIds.Contains(p.Id)
            }).ToList();

            ViewBag.ProfileUserName = targetUser.UserName;
            return View(model);
        }

        private static async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsFolder = Path.Combine("wwwroot", "images", "posts");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/images/posts/{fileName}";
        }
    }
}
