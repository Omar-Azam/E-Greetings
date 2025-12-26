using E_Greetings.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Greetings.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Categories()
        {
            // For now, if no categories in DB, we might want to seed some or just show empty
            var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Categories");

            // Case-insensitive search
            var category = await _context.Categories
                .Include(c => c.CardTemplates) // Hypothetical navigation property, need to add to Entity if missing
                .FirstOrDefaultAsync(c => c.Name.ToLower() == id.ToLower());

            if (category == null)
            {
                // Fallback for demo if DB is empty
                ViewBag.CategoryName = id;
                return View("DetailsFallback"); // Or just show empty view
            }

            return View(category);
        }
    }
}
