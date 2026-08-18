using MiniProjectMVC.DAL;
using MiniProjectMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Services
{
    public class LayoutService : ILayoutService
    {
        private readonly AppDBContext _context;

        public LayoutService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => !c.IsDeleted)
                .Include(c => c.Products)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<int> GetProductCountAsync()
        {
            return await _context.Products.Where(p => !p.IsDeleted).CountAsync();
        }
    }
}
