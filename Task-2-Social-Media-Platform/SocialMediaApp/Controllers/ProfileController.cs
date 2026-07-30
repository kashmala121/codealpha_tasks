using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;
using SocialMediaApp.Models.ViewModels;

namespace SocialMediaApp.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Profile/Index/{userName}
        [HttpGet]
        public async Task<IActionResult> Index(string? userName)
        {
            var currentUserId = _userManager.GetUserId(User);

            ApplicationUser? profileUser;
            if (string.IsNullOrEmpty(userName))
            {
                if (currentUserId == null) return RedirectToAction("Login", "Account");
                profileUser = await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.Id == currentUserId);
            }
            else
            {
                profileUser = await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.UserName == userName);
            }

            if (profileUser == null) return NotFound();

            var followersCount = await _context.Follows.CountAsync(f => f.FollowingId == profileUser.Id);
            var followingCount = await _context.Follows.CountAsync(f => f.FollowerId == profileUser.Id);
            var totalPosts = await _context.Posts.CountAsync(p => p.UserId == profileUser.Id);

            var isFollowed = currentUserId != null &&
                await _context.Follows.AnyAsync(f => f.FollowerId == currentUserId && f.FollowingId == profileUser.Id);

            var posts = await _context.Posts
                .Where(p => p.UserId == profileUser.Id)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var savedIds = currentUserId == null
                ? new HashSet<int>()
                : (await _context.SavedPosts.Where(s => s.UserId == currentUserId).Select(s => s.PostId).ToListAsync()).ToHashSet();

            var viewModel = new ProfileViewModel
            {
                UserId = profileUser.Id,
                FullName = profileUser.FullName,
                UserName = profileUser.UserName ?? string.Empty,
                Bio = profileUser.Profile?.Bio,
                Location = profileUser.Profile?.Location,
                ProfilePicturePath = profileUser.Profile?.ProfilePicturePath,
                DateJoined = profileUser.Profile?.DateJoined ?? DateTime.UtcNow,
                FollowersCount = followersCount,
                FollowingCount = followingCount,
                TotalPosts = totalPosts,
                IsOwnProfile = currentUserId == profileUser.Id,
                IsFollowedByCurrentUser = isFollowed,
                Posts = posts.Select(p => new PostViewModel
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    UserName = profileUser.UserName ?? string.Empty,
                    FullName = profileUser.FullName,
                    ProfilePicturePath = profileUser.Profile?.ProfilePicturePath,
                    Content = p.Content,
                    ImagePath = p.ImagePath,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    LikeCount = p.Likes.Count,
                    CommentCount = p.Comments.Count,
                    IsLikedByCurrentUser = currentUserId != null && p.Likes.Any(l => l.UserId == currentUserId),
                    IsOwnPost = currentUserId == p.UserId,
                    IsSavedByCurrentUser = savedIds.Contains(p.Id)
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: /Profile/Edit
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = _userManager.GetUserId(User)!;
            var user = await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                Bio = user.Profile?.Bio,
                Location = user.Profile?.Location,
                ExistingProfilePicturePath = user.Profile?.ProfilePicturePath
            };

            return View(model);
        }

        // POST: /Profile/Edit
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User)!;
            var user = await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();

            if (model.ProfilePicture != null)
            {
                var ext = Path.GetExtension(model.ProfilePicture.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError(nameof(model.ProfilePicture), "Only image files (jpg, jpeg, png, gif, webp) are allowed.");
                }
                else if (model.ProfilePicture.Length > MaxImageSizeBytes)
                {
                    ModelState.AddModelError(nameof(model.ProfilePicture), "Image must be smaller than 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                model.ExistingProfilePicturePath = user.Profile?.ProfilePicturePath;
                return View(model);
            }

            user.FullName = model.FullName;

            if (user.Profile == null)
            {
                user.Profile = new UserProfile { UserId = user.Id, DateJoined = DateTime.UtcNow };
                _context.UserProfiles.Add(user.Profile);
            }

            user.Profile.Bio = model.Bio;
            user.Profile.Location = model.Location;

            if (model.ProfilePicture != null)
            {
                var uploadsFolder = Path.Combine("wwwroot", "images", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfilePicture.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(stream);
                }

                user.Profile.ProfilePicturePath = $"/images/profiles/{fileName}";
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile updated successfully.";
            return RedirectToAction("Index", new { userName = user.UserName });
        }

        // GET: /Profile/Followers/{userName}
        [HttpGet]
        public async Task<IActionResult> Followers(string userName)
        {
            var currentUserId = _userManager.GetUserId(User);
            var profileUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (profileUser == null) return NotFound();

            var followerIds = await _context.Follows
                .Where(f => f.FollowingId == profileUser.Id)
                .Select(f => f.FollowerId)
                .ToListAsync();

            var users = await _context.Users
                .Include(u => u.Profile)
                .Where(u => followerIds.Contains(u.Id))
                .ToListAsync();

            var currentUserFollowing = currentUserId == null
                ? new List<string>()
                : await _context.Follows.Where(f => f.FollowerId == currentUserId).Select(f => f.FollowingId).ToListAsync();

            var model = new UserListViewModel
            {
                PageTitle = "Followers",
                ProfileUserId = profileUser.Id,
                ProfileUserName = profileUser.UserName ?? string.Empty,
                Users = users.Select(u => new UserListItemViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FullName = u.FullName,
                    ProfilePicturePath = u.Profile?.ProfilePicturePath,
                    Bio = u.Profile?.Bio,
                    IsFollowedByCurrentUser = currentUserFollowing.Contains(u.Id),
                    IsCurrentUser = u.Id == currentUserId
                }).ToList()
            };

            return View(model);
        }

        // GET: /Profile/Following/{userName}
        [HttpGet]
        public async Task<IActionResult> Following(string userName)
        {
            var currentUserId = _userManager.GetUserId(User);
            var profileUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (profileUser == null) return NotFound();

            var followingIds = await _context.Follows
                .Where(f => f.FollowerId == profileUser.Id)
                .Select(f => f.FollowingId)
                .ToListAsync();

            var users = await _context.Users
                .Include(u => u.Profile)
                .Where(u => followingIds.Contains(u.Id))
                .ToListAsync();

            var currentUserFollowing = currentUserId == null
                ? new List<string>()
                : await _context.Follows.Where(f => f.FollowerId == currentUserId).Select(f => f.FollowingId).ToListAsync();

            var model = new UserListViewModel
            {
                PageTitle = "Following",
                ProfileUserId = profileUser.Id,
                ProfileUserName = profileUser.UserName ?? string.Empty,
                Users = users.Select(u => new UserListItemViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FullName = u.FullName,
                    ProfilePicturePath = u.Profile?.ProfilePicturePath,
                    Bio = u.Profile?.Bio,
                    IsFollowedByCurrentUser = currentUserFollowing.Contains(u.Id),
                    IsCurrentUser = u.Id == currentUserId
                }).ToList()
            };

            return View(model);
        }
    }
}
