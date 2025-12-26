using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Greetings.Models.Entities
{
    public class SentCard
    {
        [Key]
        public Guid SentCardId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public Users User { get; set; }

        [ForeignKey("Template")]
        public int TemplateId { get; set; }
        public CardTemplate Template { get; set; }

        [Required]
        public string RecipientEmail { get; set; }

        public string Subject { get; set; }
        public string Message { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
