using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Greetings.Models.Entities
{
    public class Subscription
    {
        [Key]
        public int SubscriptionId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public Users User { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } // Valid for 1 month usually

        public bool IsActive { get; set; } = false; // Admin activates this manually after payment check

        // Store the 10+ emails required for subscription
        public string SubscriberEmails { get; set; } // Comma separated list of emails

        public string PaymentReference { get; set; } // To help admin verify
    }
}
