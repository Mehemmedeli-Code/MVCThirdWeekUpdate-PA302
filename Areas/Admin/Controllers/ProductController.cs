using MiniProjectMVC.DAL;
using MiniProjectMVC.Models;
using MiniProjectMVC.Utilities.Enums;
using MiniProjectMVC.Utilities.Extensions;
using MiniProjectMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class ProductController : Controller
    {
        private readonly AppDBContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDBContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<AdminProductItemVM> productVMs = await _context.Products
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.Id)
                .Select(p => new AdminProductItemVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    SKU = p.SKU,
                    Image = p.Image,
                    CategoryName = p.Category.Name,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return View(productVMs);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product is null) return NotFound();

            return View(product);
        }

        public async Task<IActionResult> Create()
        {
            CreateProductVM productVM = new CreateProductVM
            {
                Categories = await _context.Categories.Where(c => !c.IsDeleted).ToListAsync()
            };

            return View(productVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            productVM.Categories = await _context.Categories.Where(c => !c.IsDeleted).ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(productVM);
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.Id == productVM.CategoryId && !c.IsDeleted);
            if (!categoryExists)
            {
                ModelState.AddModelError(nameof(CreateProductVM.CategoryId), "This category does not exist");
                return View(productVM);
            }

            bool skuExists = await _context.Products.AnyAsync(p => p.SKU == productVM.SKU && !p.IsDeleted);
            if (skuExists)
            {
                ModelState.AddModelError(nameof(CreateProductVM.SKU), "This SKU already exists");
                return View(productVM);
            }

            if (!productVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError(nameof(CreateProductVM.Photo), "File type must be image");
                return View(productVM);
            }

            if (!productVM.Photo.ValidateSize(FileSize.MB, 2))
            {
                ModelState.AddModelError(nameof(CreateProductVM.Photo), "File size must be less than 2 MB");
                return View(productVM);
            }

            string fileName = await productVM.Photo.CreateFileAsync(_env.WebRootPath, "uploads", "products");

            Product product = new Product
            {
                Name = productVM.Name,
                Description = productVM.Description,
                Price = productVM.Price,
                SKU = productVM.SKU,
                CategoryId = productVM.CategoryId,
                Image = fileName,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Product? existed = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (existed is null) return NotFound();

            UpdateProductVM productVM = new UpdateProductVM
            {
                Name = existed.Name,
                Description = existed.Description,
                Price = existed.Price,
                SKU = existed.SKU,
                CategoryId = existed.CategoryId,
                Image = existed.Image,
                Categories = await _context.Categories.Where(c => !c.IsDeleted).ToListAsync()
            };

            return View(productVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, UpdateProductVM productVM)
        {
            if (id is null || id < 1) return BadRequest();

            productVM.Categories = await _context.Categories.Where(c => !c.IsDeleted).ToListAsync();

            Product? existed = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
            if (existed is null) return NotFound();

            productVM.Image = existed.Image;

            if (!ModelState.IsValid)
            {
                return View(productVM);
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.Id == productVM.CategoryId && !c.IsDeleted);
            if (!categoryExists)
            {
                ModelState.AddModelError(nameof(UpdateProductVM.CategoryId), "This category does not exist");
                return View(productVM);
            }

            bool skuExists = await _context.Products.AnyAsync(p => p.SKU == productVM.SKU && p.Id != id && !p.IsDeleted);
            if (skuExists)
            {
                ModelState.AddModelError(nameof(UpdateProductVM.SKU), "This SKU already exists");
                return View(productVM);
            }

            if (productVM.Photo is not null)
            {
                if (!productVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.Photo), "File type must be image");
                    return View(productVM);
                }

                if (!productVM.Photo.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.Photo), "File size must be less than 2 MB");
                    return View(productVM);
                }

                string newFileName = await productVM.Photo.CreateFileAsync(_env.WebRootPath, "uploads", "products");
                existed.Image.DeleteFile(_env.WebRootPath, "uploads", "products");
                existed.Image = newFileName;
            }

            existed.Name = productVM.Name;
            existed.Description = productVM.Description;
            existed.Price = productVM.Price;
            existed.SKU = productVM.SKU;
            existed.CategoryId = productVM.CategoryId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Product? existed = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (existed is null) return NotFound();

            existed.Image.DeleteFile(_env.WebRootPath, "uploads", "products");

            _context.Products.Remove(existed);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
