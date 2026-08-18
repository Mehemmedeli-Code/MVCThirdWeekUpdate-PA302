using MiniProjectMVC.DAL;
using MiniProjectMVC.Models;
using MiniProjectMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBContext _context;

        public ProductController(AppDBContext context)
        {
            _context = context;
        }

        //Shop sehifesi
        public async Task<IActionResult> Index(int? categoryId, string? search, int page = 1)
        {
            if (page < 1) page = 1;

            IQueryable<Product> query = _context.Products.Where(p => !p.IsDeleted);

            if (categoryId is not null && categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            int count = await query.CountAsync();
            int take = 9;
            int totalPage = (int)Math.Ceiling((decimal)count / take);

            if (totalPage > 0 && page > totalPage) page = totalPage;

            List<ProductItemVM> productVMs = await query
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * take)
                .Take(take)
                .Select(p => new ProductItemVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.Image,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            ShopVM shopVM = new ShopVM
            {
                Products = productVMs,
                Categories = await _context.Categories
                    .Where(c => !c.IsDeleted)
                    .Include(c => c.Products)
                    .ToListAsync(),
                CategoryId = categoryId,
                Search = search,
                CurrentPage = page,
                TotalPage = totalPage
            };

            return View(shopVM);
        }

        //Shop Detail sehifesi
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product is null) return NotFound();

            DetailVM detailVM = new DetailVM
            {
                Product = product,

                RelatedProducts = await _context.Products
                    .Where(p => p.CategoryId == product.CategoryId && p.Id != id && !p.IsDeleted)
                    .Take(8)
                    .Select(p => new ProductItemVM
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Image = p.Image,
                        CategoryName = p.Category.Name
                    })
                    .ToListAsync()
            };

            return View(detailVM);
        }
    }
}
