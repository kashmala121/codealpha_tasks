namespace SocialMediaApp.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalPosts { get; set; }
        public int TotalComments { get; set; }
        public int TotalLikes { get; set; }
        public int TotalFollows { get; set; }

        public List<PostViewModel> RecentPosts { get; set; } = new();
    }
}
