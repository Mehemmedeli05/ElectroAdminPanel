using System.ComponentModel.DataAnnotations;

namespace ElectroAdminPanel.Models
{
    public class Product:BaseModel
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; }
     
        public string? ImageURL { get; set; }
    }
}
