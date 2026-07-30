namespace SocialMediaApp.Models.ViewModels
{
    public class ProfileViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? Location { get; set; }
        public string? ProfilePicturePath { get; set; }
        public DateTime DateJoined { get; set; }

        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int TotalPosts { get; set; }

        public bool IsOwnProfile { get; set; }
        public bool IsFollowedByCurrentUser { get; set; }

        public List<PostViewModel> Posts { get; set; } = new();
    }
}
