namespace SocialMediaApp.Models.ViewModels
{
    public class SearchViewModel
    {
        public string Query { get; set; } = string.Empty;
        public List<ProfileViewModel> Users { get; set; } = new();
        public List<PostViewModel> Posts { get; set; } = new();
    }
}
