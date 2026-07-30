using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Models;
using SocialMediaApp.Models.ViewModels;

namespace SocialMediaApp.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SearchController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Search?q=...
        [HttpGet]
        public async Task<IActionResult> Index(string? q)
        {
            var model = new SearchViewModel { Query = q ?? string.Empty };

            if (string.IsNullOrWhiteSpace(q))
            {
                return View(model);
            }

            var currentUserId = _userManager.GetUserId(User);
            var term = q.Trim();

            var savedIds = currentUserId == null
                ? new HashSet<int>()
                : (await _context.SavedPosts.Where(s => s.UserId == currentUserId).Select(s => s.PostId).ToListAsync()).ToHashSet();

            // ----- Search users by username or full name -----
            var users = await _context.Users
                .Include(u => u.Profile)
                .Where(u => u.UserName!.Contains(term) || u.FullName.Contains(term))
                .Take(20)
                .ToListAsync();

            foreach (var u in users)
            {
                var followersCount = await _context.Follows.CountAsync(f => f.FollowingId == u.Id);
                var followingCount = await _context.Follows.CountAsync(f => f.FollowerId == u.Id);
                var totalPosts = await _context.Posts.CountAsync(p => p.UserId == u.Id);
                var isFollowed = currentUserId != null &&
                    await _context.Follows.AnyAsync(f => f.FollowerId == currentUserId && f.FollowingId == u.Id);

                model.Users.Add(new ProfileViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FullName = u.FullName,
                    Bio = u.Profile?.Bio,
                    Location = u.Profile?.Location,
                    ProfilePicturePath = u.Profile?.ProfilePicturePath,
                    DateJoined = u.Profile?.DateJoined ?? DateTime.UtcNow,
                    FollowersCount = followersCount,
                    FollowingCount = followingCount,
                    TotalPosts = totalPosts,
                    IsOwnProfile = currentUserId == u.Id,
                    IsFollowedByCurrentUser = isFollowed
                });
            }

            // ----- Search posts by content -----
            var posts = await _context.Posts
                .Include(p => p.User)
                    .ThenInclude(u => u!.Profile)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.Content.Contains(term))
                .OrderByDescending(p => p.CreatedAt)
                .Take(20)
                .ToListAsync();

            model.Posts = posts.Select(p => new PostViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = p.User!.UserName ?? string.Empty,
                FullName = p.User.FullName,
                ProfilePicturePath = p.User.Profile?.ProfilePicturePath,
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

            return View(model);
        }
    }
}
