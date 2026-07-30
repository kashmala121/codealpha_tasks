namespace SocialMediaApp.Models.ViewModels
{
    public class PostViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePicturePath { get; set; }

        public string Content { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public bool IsOwnPost { get; set; }
        public bool IsSavedByCurrentUser { get; set; }

        public List<CommentViewModel> Comments { get; set; } = new();
    }
}
