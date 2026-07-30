using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models.ViewModels
{
    public class CreatePostViewModel
    {
        [Required(ErrorMessage = "Post content cannot be empty.")]
        [StringLength(2000, ErrorMessage = "Post cannot exceed 2000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Post Image (optional)")]
        public IFormFile? Image { get; set; }
    }
}
