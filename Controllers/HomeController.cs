using Microsoft.AspNetCore.Mvc;
using YemekTarifPaylasimSistemi.Data;

namespace YemekTarifPaylasimSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var recipes = _context.Recipes
                .OrderByDescending(r => r.Id)
                .Take(4)
                .ToList();

            return View(recipes);
        }
    }
}