using MiniProjectMVC.DAL;
using MiniProjectMVC.Models;
using MiniProjectMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class CategoryController : Controller
    {
        private readonly AppDBContext _context;

        public CategoryController(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<CategoryItemVM> categoryVMs = await _context.Categories
                .Where(c => !c.IsDeleted)
                .Select(c => new CategoryItemVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = c.Products.Count,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return View(categoryVMs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryVM categoryVM)
        {
            if (!ModelState.IsValid)
            {
                return View(categoryVM);
            }

            bool exists = await _context.Categories.AnyAsync(c => c.Name.ToLower() == categoryVM.Name.ToLower() && !c.IsDeleted);
            if (exists)
            {
                ModelState.AddModelError(nameof(CreateCategoryVM.Name), "This category already exists");
                return View(categoryVM);
            }

            Category category = new Category
            {
                Name = categoryVM.Name,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Category? existed = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (existed is null) return NotFound();

            UpdateCategoryVM categoryVM = new UpdateCategoryVM
            {
                Name = existed.Name
            };

            return View(categoryVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, UpdateCategoryVM categoryVM)
        {
            if (id is null || id < 1) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(categoryVM);
            }

            Category? existed = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (existed is null) return NotFound();

            bool exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == categoryVM.Name.ToLower() && c.Id != id && !c.IsDeleted);
            if (exists)
            {
                ModelState.AddModelError(nameof(UpdateCategoryVM.Name), "This category already exists");
                return View(categoryVM);
            }

            existed.Name = categoryVM.Name;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Category? existed = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (existed is null) return NotFound();

            _context.Categories.Remove(existed);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
