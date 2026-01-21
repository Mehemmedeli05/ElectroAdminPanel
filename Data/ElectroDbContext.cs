using ElectroAdminPanel.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElectroAdminPanel.Data
{
    public class ElectroDbContext : IdentityDbContext<AppUser>
    {
        public ElectroDbContext(DbContextOptions options) : base(options)
        {
        }
        
        public DbSet<Product> Products { get; set; }
    }
}
