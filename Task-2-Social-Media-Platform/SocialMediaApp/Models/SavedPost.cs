using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models
{
    public class SavedPost
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        public int PostId { get; set; }
        public Post? Post { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
