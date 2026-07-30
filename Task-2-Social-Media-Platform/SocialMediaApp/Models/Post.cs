using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Post content cannot be empty.")]
        [StringLength(2000, ErrorMessage = "Post cannot exceed 2000 characters.")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Post Image")]
        public string? ImagePath { get; set; }

        [Display(Name = "Posted On")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Last Updated")]
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
    }
}
