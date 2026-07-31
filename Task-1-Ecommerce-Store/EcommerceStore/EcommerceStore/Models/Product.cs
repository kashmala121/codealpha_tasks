using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceStore.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        public string? ShortDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 999999, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        /// <summary>Optional strikethrough price to show a discount ("Special Offer").</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? CompareAtPrice { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int StockQuantity { get; set; }

        [Required]
        public string SKU { get; set; } = string.Empty;

        /// <summary>Main image, relative to wwwroot (e.g. /images/products/abc.jpg).</summary>
        public string ImageUrl { get; set; } = "/images/products/placeholder.png";

        public bool IsFeatured { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsNewArrival { get; set; } = true;
        public bool IsActive { get; set; } = true;

        [Range(0, 5)]
        public double AverageRating { get; set; } = 0;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }

        // Navigation
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();

        [NotMapped]
        public bool InStock => StockQuantity > 0;

        [NotMapped]
        public int? DiscountPercentage =>
            CompareAtPrice.HasValue && CompareAtPrice > Price
                ? (int)Math.Round((1 - (Price / CompareAtPrice.Value)) * 100)
                : null;
    }
}
