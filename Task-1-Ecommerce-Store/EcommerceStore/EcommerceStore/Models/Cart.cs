using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceStore.Models
{
    /// <summary>
    /// One cart per user (persisted). Anonymous/guest carts are handled via Session
    /// in ICartService and merged into this table on login (see CartService).
    /// </summary>
    public class Cart
    {
        public int CartId { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        /// <summary>Used to identify guest carts before login (stored in a cookie/session).</summary>
        public string? SessionId { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        [NotMapped]
        public decimal SubTotal => CartItems.Sum(i => i.Quantity * i.UnitPrice);

        [NotMapped]
        public int TotalItems => CartItems.Sum(i => i.Quantity);
    }

    public class CartItem
    {
        public int CartItemId { get; set; }

        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; } = 1;

        /// <summary>Snapshot of the product's price at the time it was added.</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public DateTime AddedOn { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
