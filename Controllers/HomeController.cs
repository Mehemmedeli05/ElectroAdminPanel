using ElectroAdminPanel.Data;
using Microsoft.AspNetCore.Mvc;

namespace ElectroAdminPanel.Controllers
{
    public class HomeController : Controller
    { private ElectroDbContext _context { get; }
        public HomeController(ElectroDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Products.Where(p=>!p.IsDeleted));
        }
    }
}
