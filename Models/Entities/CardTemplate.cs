using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Greetings.Models.Entities
{
    public class CardTemplate
    {
        [Key]
        public int TemplateId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string ImageUrl { get; set; } // Path to the template image

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public bool IsPremium { get; set; } = false; // For basic vs subscribed users if needed
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
