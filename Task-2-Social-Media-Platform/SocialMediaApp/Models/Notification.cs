using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models
{
    public enum NotificationType
    {
        Follow = 0,
        Like = 1,
        Comment = 2,
        NewPost = 3
    }

    public class Notification
    {
        [Key]
        public int Id { get; set; }

        // The person who receives / sees this notification
        [Required]
        public string RecipientId { get; set; } = string.Empty;
        public ApplicationUser? Recipient { get; set; }

        // The person whose action triggered the notification
        [Required]
        public string ActorId { get; set; } = string.Empty;
        public ApplicationUser? Actor { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        public int? PostId { get; set; }
        public Post? Post { get; set; }

        [StringLength(300)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
