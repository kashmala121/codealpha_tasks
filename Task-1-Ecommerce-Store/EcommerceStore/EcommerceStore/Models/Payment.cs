using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceStore.Models
{
    public enum PaymentStatus
    {
        Pending = 0,
        Completed = 1,
        Failed = 2,
        Refunded = 3
    }

    /// <summary>
    /// Records a payment attempt/result for an order. This is a simple internal ledger —
    /// no real gateway is wired up (COD / "Card - Demo" are simulated), so this can be
    /// swapped for Stripe/PayPal later without touching the Order model.
    /// </summary>
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = "Cash on Delivery";
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>Simulated transaction reference for demo card payments.</summary>
        public string? TransactionReference { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
