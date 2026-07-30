using Microsoft.AspNetCore.Identity;

namespace SocialMediaApp.Models
{
    // Extends the built-in Identity user with app-specific navigation properties
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        // 1-1 relationship with the profile
        public UserProfile? Profile { get; set; }

        // 1-many
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();

        // People this user follows (this user is the Follower)
        public ICollection<Follow> Following { get; set; } = new List<Follow>();

        // People who follow this user (this user is the one being Followed)
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();
    }
}
