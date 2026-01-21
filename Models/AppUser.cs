using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ElectroAdminPanel.Models
{
    public class AppUser:IdentityUser
    {
        [Required]
        public string FullName { get; set; }
        public bool IsActivate {  get; set; }

    }
}
