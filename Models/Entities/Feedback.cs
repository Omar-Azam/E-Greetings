using System.ComponentModel.DataAnnotations;

namespace E_Greetings.Models.Entities
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
