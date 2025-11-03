using Microsoft.AspNetCore.Mvc;
using WebMVC8.Data;
using WebMVC8.Models;
using Microsoft.EntityFrameworkCore;

namespace WebMVC8.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly TrainingDbContext _context;
        private readonly DataAccess _data;

        public QuestionsController(TrainingDbContext context)
        {
            _context = context;
            _data = new DataAccess(context);
        }

        // GET: /Questions?search=...
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search ?? "";
            var items = await _data.GetQuestionsbySearchAsync(search ?? "");
            return View(items);
        }

        // GET: /Questions/Create
        public IActionResult Create() => View(new Questions());

        // POST: /Questions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Questions model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Questions.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Questions/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Questions.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Questions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Questions model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Questions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Questions.FirstOrDefaultAsync(q => q.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /Questions/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Questions.FirstOrDefaultAsync(q => q.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Questions/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Questions model)
        {
            var entity = await _context.Questions.FindAsync(model.Id);
            if (entity == null) return NotFound();
            _context.Questions.Remove(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
