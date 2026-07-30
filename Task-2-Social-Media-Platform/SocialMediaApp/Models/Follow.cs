using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models
{
    public class Follow
    {
        [Key]
        public int Id { get; set; }

        // The user who initiates the follow
        [Required]
        public string FollowerId { get; set; } = string.Empty;
        public ApplicationUser? Follower { get; set; }

        // The user being followed
        [Required]
        public string FollowingId { get; set; } = string.Empty;
        public ApplicationUser? Following { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
