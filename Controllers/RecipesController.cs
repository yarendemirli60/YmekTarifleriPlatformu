using Microsoft.AspNetCore.Mvc;
using YemekTarifPaylasimSistemi.Data;
using YemekTarifPaylasimSistemi.Models;

namespace YemekTarifPaylasimSistemi.Controllers
{
    public class RecipesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public RecipesController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index(string? search, string? category)
        {
            var recipes = _context.Recipes.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                recipes = recipes.Where(r =>
                    r.Title.Contains(search) ||
                    r.Description.Contains(search) ||
                    r.Category.Contains(search));
            }

            if (!string.IsNullOrEmpty(category) && category != "Tümü")
            {
                recipes = recipes.Where(r => r.Category == category);
            }

            ViewBag.Search = search;
            ViewBag.Category = category;

            return View(recipes.ToList());
        }

        public IActionResult Details(int id)
        {
            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            var comments = _context.Comments
                .Where(c => c.RecipeId == id)
                .ToList();

            ViewBag.Comments = comments;

            var userId = HttpContext.Session.GetInt32("UserId");

            ViewBag.IsFavorite = userId != null &&
                                  _context.Favorites.Any(f => f.UserId == userId.Value && f.RecipeId == id);

            return View(recipe);
        }

        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Recipes/Create" });
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Recipe recipe, IFormFile imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Recipes/Create" });
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                recipe.ImageUrl = "/uploads/" + fileName;
            }

            recipe.UserId = userId.Value;

            _context.Recipes.Add(recipe);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (recipe.UserId != userId.Value)
            {
                return Forbid();
            }

            return View(recipe);
        }

        [HttpPost]
        public IActionResult Edit(Recipe recipe, IFormFile? imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var existingRecipe = _context.Recipes.FirstOrDefault(r => r.Id == recipe.Id);

            if (existingRecipe == null)
            {
                return NotFound();
            }

            if (existingRecipe.UserId != userId.Value)
            {
                return Forbid();
            }

            existingRecipe.Title = recipe.Title;
            existingRecipe.Description = recipe.Description;
            existingRecipe.Category = recipe.Category;
            existingRecipe.ServingCount = recipe.ServingCount;
            existingRecipe.PrepTime = recipe.PrepTime;
            existingRecipe.CookTime = recipe.CookTime;
            existingRecipe.Ingredients = recipe.Ingredients;
            existingRecipe.Instructions = recipe.Instructions;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                existingRecipe.ImageUrl = "/uploads/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = existingRecipe.Id });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (recipe.UserId != userId.Value)
            {
                return Forbid();
            }

            _context.Recipes.Remove(recipe);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddComment(int recipeId, string content)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Recipes/Details/" + recipeId });
            }

            var comment = new Comment
            {
                RecipeId = recipeId,
                UserId = userId.Value,
                Content = content
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = recipeId });
        }

        [HttpPost]
        public IActionResult ToggleFavorite(int recipeId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Recipes/Details/" + recipeId });
            }

            var favorite = _context.Favorites
                .FirstOrDefault(f => f.UserId == userId.Value && f.RecipeId == recipeId);

            if (favorite == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId.Value,
                    RecipeId = recipeId
                });
            }
            else
            {
                _context.Favorites.Remove(favorite);
            }

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = recipeId });
        }
    }
}