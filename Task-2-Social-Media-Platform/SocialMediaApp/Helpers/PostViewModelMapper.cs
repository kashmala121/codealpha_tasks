using System.Text.RegularExpressions;
using SocialMediaApp.Models;
using SocialMediaApp.Models.ViewModels;

namespace SocialMediaApp.Helpers
{
    public static class PostViewModelMapper
    {
        public static PostViewModel ToViewModel(Post p, string? currentUserId, HashSet<int>? savedPostIds = null)
        {
            return new PostViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = p.User?.UserName ?? string.Empty,
                FullName = p.User?.FullName ?? string.Empty,
                ProfilePicturePath = p.User?.Profile?.ProfilePicturePath,
                Content = p.Content,
                ImagePath = p.ImagePath,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                LikeCount = p.Likes?.Count ?? 0,
                CommentCount = p.Comments?.Count ?? 0,
                IsLikedByCurrentUser = currentUserId != null && (p.Likes?.Any(l => l.UserId == currentUserId) ?? false),
                IsOwnPost = currentUserId != null && p.UserId == currentUserId,
                IsSavedByCurrentUser = savedPostIds != null && savedPostIds.Contains(p.Id)
            };
        }

        public static List<PostViewModel> ToViewModels(IEnumerable<Post> posts, string? currentUserId, HashSet<int>? savedPostIds = null)
        {
            return posts.Select(p => ToViewModel(p, currentUserId, savedPostIds)).ToList();
        }

        // Extracts unique #hashtags from a post's content, e.g. "Loving #sunset and #travel" -> ["sunset", "travel"]
        private static readonly Regex HashtagRegex = new(@"#(\w+)", RegexOptions.Compiled);

        public static List<string> ExtractHashtags(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return new List<string>();

            return HashtagRegex.Matches(content)
                .Select(m => m.Groups[1].Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
