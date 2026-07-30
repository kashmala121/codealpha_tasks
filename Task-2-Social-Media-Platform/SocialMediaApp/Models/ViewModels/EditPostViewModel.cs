using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Models.ViewModels
{
    public class EditPostViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Post content cannot be empty.")]
        [StringLength(2000, ErrorMessage = "Post cannot exceed 2000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; } = string.Empty;

        public string? ExistingImagePath { get; set; }

        [Display(Name = "Replace Image (optional)")]
        public IFormFile? Image { get; set; }

        [Display(Name = "Remove current image")]
        public bool RemoveImage { get; set; }
    }
}
