using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FinancialTracker.Models;
using FinancialTracker.Models.ViewModels;
using FinancialTracker.Services;

namespace FinancialTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserService _userService;
        private readonly IProjectService _projectService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            IUserService userService,
            IProjectService projectService,
            UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _projectService = projectService;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var dashboardViewModel = await _userService.GetDashboardViewModelAsync(userId);
                return View(dashboardViewModel);
            }
            catch (ArgumentException)
            {
                return RedirectToAction("Login", "Account");
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var users = await _userService.GetAllUsersAsync();
            var projects = await _projectService.GetAllProjectsAsync();

            ViewBag.TotalUsers = users.Count();
            ViewBag.TotalProjects = projects.Count();
            ViewBag.TotalInvestmentValue = projects.Sum(p => p.TotalCapital);

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
