using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinancialTracker.Models;
using FinancialTracker.Services;

namespace FinancialTracker.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IUserService _userService;

        public ProjectsController(
            IProjectService projectService,
            IUserService userService)
        {
            _projectService = projectService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return View(projects);
        }

        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,TotalCapital")] Project project)
        {
            if (ModelState.IsValid)
            {
                await _projectService.CreateProjectAsync(project);
                return RedirectToAction(nameof(Index));
            }
            return View(project);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,TotalCapital,CreatedAt")] Project project)
        {
            if (id != project.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _projectService.UpdateProjectAsync(project);
                return RedirectToAction(nameof(Index));
            }
            return View(project);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _projectService.DeleteProjectAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageParticipants(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            ViewBag.Project = project;
            ViewBag.Users = await _userService.GetAllUsersAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddParticipant(int projectId, string userId, decimal percentageShare)
        {
            var success = await _projectService.AddUserToProjectAsync(userId, projectId, percentageShare);
            if (!success)
            {
                TempData["Error"] = "Failed to add participant. Please check the percentage share.";
            }
            else
            {
                TempData["Success"] = "Participant added successfully.";
            }

            return RedirectToAction(nameof(ManageParticipants), new { id = projectId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveParticipant(int projectId, string userId)
        {
            var success = await _projectService.RemoveUserFromProjectAsync(userId, projectId);
            if (success)
            {
                TempData["Success"] = "Participant removed successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to remove participant.";
            }

            return RedirectToAction(nameof(ManageParticipants), new { id = projectId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateParticipantShare(int projectId, string userId, decimal newPercentageShare)
        {
            var success = await _projectService.UpdateUserShareAsync(userId, projectId, newPercentageShare);

            if (!success)
            {
                TempData["Error"] = "Failed to update share percentage. Check that total share doesn't exceed 100%.";
            }
            else
            {
                TempData["Success"] = "Share percentage updated successfully.";
            }

            return RedirectToAction(nameof(ManageParticipants), new { id = projectId });
        }



    }
} 