using FinancialTracker.Models;
using FinancialTracker.Models.ViewModels;
using FinancialTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinancialTracker.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserService _userService;
        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IUserService userService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();

            var userViewModels = new List<UserListViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserListViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = roles.FirstOrDefault() ?? "No Role",
                    CurrentBalance = user.CurrentBalance
                });
            }

            return View(userViewModels); // ✅ كده الموديل صح
        }


        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new[] { "User", "Admin" };
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new[] { "User", "Admin" };
                return View(model);
            }

            var result = await _userService.CreateUserAsync(model);
            if (result.Succeeded)
            {
                TempData["Success"] = "User created successfully!";
                return RedirectToAction("AdminDashboard", "Home");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            ViewBag.Roles = new[] { "User", "Admin" };
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var model = new UserEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                CurrentBalance = user.CurrentBalance,
                Role = (await _userService.GetUserRoleAsync(user)) ?? "No Role"
            };

            ViewBag.Roles = await _userService.GetAllRolesAsync();
            return View(model); // ✅ Now you're passing the correct ViewModel
        }


        [HttpPost]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = await _userService.GetAllRolesAsync();
                return View(model);
            }

            var updated = await _userService.UpdateUserAsync(model);
            if (!updated) return NotFound();

            return RedirectToAction("Index");
        }
        
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _userService.DeleteUserAsync(id);
            return RedirectToAction("Index");
        }


    }
}
