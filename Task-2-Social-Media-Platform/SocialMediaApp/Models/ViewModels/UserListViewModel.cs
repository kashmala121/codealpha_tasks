namespace SocialMediaApp.Models.ViewModels
{
    public class UserListItemViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePicturePath { get; set; }
        public string? Bio { get; set; }
        public bool IsFollowedByCurrentUser { get; set; }
        public bool IsCurrentUser { get; set; }
    }

    public class UserListViewModel
    {
        public string PageTitle { get; set; } = string.Empty;
        public string ProfileUserId { get; set; } = string.Empty;
        public string ProfileUserName { get; set; } = string.Empty;
        public List<UserListItemViewModel> Users { get; set; } = new();
    }
}
