using Microsoft.AspNetCore.Mvc;
using YemekTarifPaylasimSistemi.Data;

namespace YemekTarifPaylasimSistemi.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string section = "tarifler")
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId.Value);

            var myRecipes = _context.Recipes
                .Where(r => r.UserId == userId.Value)
                .ToList();

            var favoriteRecipeIds = _context.Favorites
                .Where(f => f.UserId == userId.Value)
                .Select(f => f.RecipeId)
                .ToList();

            var favoriteRecipes = _context.Recipes
                .Where(r => favoriteRecipeIds.Contains(r.Id))
                .ToList();

            var myComments = _context.Comments
                .Where(c => c.UserId == userId.Value)
                .ToList();

            ViewBag.Section = section;
            ViewBag.MyRecipes = myRecipes;
            ViewBag.FavoriteRecipes = favoriteRecipes;
            ViewBag.MyComments = myComments;
            ViewBag.Favorites = favoriteRecipes.Count;
            ViewBag.Comments = myComments.Count;

            return View(user);
        }
    }
}