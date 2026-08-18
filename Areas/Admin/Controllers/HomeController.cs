using MiniProjectMVC.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class HomeController : Controller
    {
        private readonly AppDBContext _context;

        public HomeController(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ProductCount = await _context.Products.Where(p => !p.IsDeleted).CountAsync();
            ViewBag.CategoryCount = await _context.Categories.Where(c => !c.IsDeleted).CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();

            return View();
        }
    }
}
