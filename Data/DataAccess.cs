using WebMVC8.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebMVC8.Data
{
    public class DataAccess
    {
        private readonly TrainingDbContext _context;

        public DataAccess(TrainingDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categories>> GetCategoriesBySearchAsync(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return await _context.Categories.ToListAsync();

            return await _context.Categories
                .Where(c =>
                    (c.Category != null && c.Category.Contains(search)) ||
                    (c.Description != null && c.Description.Contains(search)))
                .ToListAsync();
        }

        public async Task<List<Questions>> GetQuestionsbySearchAsync(string search)
        {
            IQueryable<Questions> query = _context.Questions;

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                // Use SQL LIKE so it’s fast and case-insensitive on most collations
                query = query.Where(q =>
                    (q.Category != null && EF.Functions.Like(q.Category, $"%{search}%")) 
                );
            }

            return await query
                .OrderBy(q => q.Category)
                .ThenBy(q => q.Id)
                .ToListAsync();
        }
    }
}