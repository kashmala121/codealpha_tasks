using Microsoft.AspNetCore.Identity;

namespace EcommerceStore.Models
{
    /// <summary>
    /// Extends the default IdentityUser with e-commerce specific profile fields.
    /// Roles ("Admin", "Customer") are managed separately via AspNetRoles / UserManager.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public Cart? Cart { get; set; }
    }
}
