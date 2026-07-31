using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Models
{
    /// <summary>Customer testimonial shown on the homepage.</summary>
    public class Testimonial
    {
        public int TestimonialId { get; set; }

        [Required, StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? CustomerTitle { get; set; }

        public string? AvatarUrl { get; set; }

        [Required, StringLength(500)]
        public string Message { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Email captured from the homepage newsletter sign-up form.</summary>
    public class NewsletterSubscriber
    {
        public int NewsletterSubscriberId { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime SubscribedOn { get; set; } = DateTime.UtcNow;
    }

    /// <summary>Messages submitted through the Contact Us page.</summary>
    public class ContactMessage
    {
        public int ContactMessageId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        public DateTime SentOn { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
    }
}
