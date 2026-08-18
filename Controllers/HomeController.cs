using MiniProjectMVC.DAL;
using MiniProjectMVC.Models;
using MiniProjectMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDBContext _context;

        public HomeController(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .Include(c => c.Products)
                .Take(8)
                .ToListAsync();

            List<ProductItemVM> featuredProducts = await _context.Products
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id)
                .Take(8)
                .Select(p => new ProductItemVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.Image,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            List<ProductItemVM> recentProducts = await _context.Products
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .Select(p => new ProductItemVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.Image,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            HomeVM homeVM = new HomeVM
            {
                Categories = categories,
                FeaturedProducts = featuredProducts,
                RecentProducts = recentProducts
            };

            return View(homeVM);
        }
    }
}
