using System.ComponentModel.DataAnnotations;

namespace ElectroAdminPanel.Areas.AdminPanel.ViewModel
{
    public class UpdateVM
    {
        [Required]
        public string title { get; set; }
        [Required]
        public decimal price { get; set; }
        [Required]
        public string category { get; set; }

        public IFormFile? imageFile { get; set; }
        public string? imageURL { get; set; }

        public int id_ { get; set; }    
    }
}
