using MiniProjectMVC.Models;
using MiniProjectMVC.Utilities.Enums;
using MiniProjectMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            List<AppUser> users = await _userManager.Users.ToListAsync();

            List<UserItemVM> userVMs = new List<UserItemVM>();

            foreach (AppUser user in users)
            {
                userVMs.Add(new UserItemVM
                {
                    Id = user.Id,
                    Name = user.Name,
                    Surname = user.Surname,
                    Username = user.UserName,
                    Email = user.Email,
                    Roles = (await _userManager.GetRolesAsync(user)).ToList()
                });
            }

            ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            return View(userVMs);
        }

        public async Task<IActionResult> AssignRole(string? id, string? role)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(role)) return BadRequest();

            AppUser? user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            if (!await _roleManager.RoleExistsAsync(role)) return NotFound();

            //Bir userde bir rol qalsin deye evvelki rollari silirik
            IList<string> currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Count > 0)
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
            }

            await _userManager.AddToRoleAsync(user, role);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> RemoveRole(string? id, string? role)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(role)) return BadRequest();

            AppUser? user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            if (await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.RemoveFromRoleAsync(user, role);
            }

            //Rolsuz qalmasin deye default Member veririk
            IList<string> currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Count == 0)
            {
                await _userManager.AddToRoleAsync(user, UserRole.Member.ToString());
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
