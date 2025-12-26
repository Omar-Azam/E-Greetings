using System.ComponentModel.DataAnnotations;

namespace E_Greetings.Models.Entities
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } // e.g., Birthday, Wedding, New Year

        public string Description { get; set; }

        public string ImageUrl { get; set; } // Thumbnail for the category

        public bool IsActive { get; set; } = true;
        
        public ICollection<CardTemplate> CardTemplates { get; set; }
    }
}
