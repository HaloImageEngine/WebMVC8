using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMVC8.Data;
using WebMVC8.Models;

namespace WebMVC8.Controllers
{
    public class CategoryController : Controller
    {
        private readonly TrainingDbContext _context;

        public CategoryController(TrainingDbContext context) => _context = context;

        // GET: /Category  (shows all by default; filters when q is provided)
        [HttpGet]
        public async Task<IActionResult> Index(string? q)
        {
            ViewData["q"] = q ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(q))
            {
                var da = new DataAccess(_context);
                var filtered = await da.GetCategoriesBySearchAsync(q);
                return View(filtered);
            }

            var all = await _context.Categories
                                    .AsNoTracking()
                                    .OrderBy(c => c.Category)
                                    .ToListAsync();
            return View(all);
        }

        // (Optional) If you had a separate Search action before, you can remove it
        // or keep it as a redirect to Index:
        // public IActionResult Search(string? q) => RedirectToAction(nameof(Index), new { q });

        // GET: /Category/Create
        public IActionResult Create() => View();

        // POST: /Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categories model)
        {
            if (!ModelState.IsValid) return View(model);

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
