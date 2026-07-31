namespace EcommerceStore.Models
{
    public class WishlistItem
    {
        public int WishlistItemId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public DateTime AddedOn { get; set; } = DateTime.UtcNow;
    }
}
