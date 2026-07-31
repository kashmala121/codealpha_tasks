using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>Relative path under wwwroot/images used as the category thumbnail.</summary>
        public string? ImageUrl { get; set; }

        /// <summary>URL-friendly identifier, e.g. "mens-footwear". Generated in the service layer.</summary>
        [Required]
        public string Slug { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
