using Microsoft.AspNetCore.Identity;
using FinancialTracker.Models;
using FinancialTracker.Models.ViewModels;
using FinancialTracker.Repositories;

namespace FinancialTracker.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IParticipationRepository _participationRepository;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UserService(
            IUserRepository userRepository,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IParticipationRepository participationRepository)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _participationRepository = participationRepository;
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        => await _userManager.FindByIdAsync(id);

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        => await Task.FromResult(_userManager.Users.ToList());

        public async Task<IdentityResult> CreateUserAsync(CreateUserViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.FullName,
                Email = model.Email,
                FullName = model.FullName,
                CurrentBalance = model.CurrentBalance,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync(model.Role))
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));

                await _userManager.AddToRoleAsync(user, model.Role);
            }

            return result;
        }

        public async Task<bool> UpdateUserAsync(UserEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return false;

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.CurrentBalance = model.CurrentBalance;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return false;

            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);
            await _userManager.AddToRoleAsync(user, model.Role);
            return true;
        }


        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
        public async Task<List<string>> GetAllRolesAsync()
        {
            return await Task.FromResult(_roleManager.Roles.Select(r => r.Name).ToList());
        }
        public async Task<string?> GetUserRoleAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault(); // Assuming single role per user
        }

        public async Task<bool> UserExistsAsync(string id)
        {
            return await _userRepository.ExistsAsync(id);
        }

        public async Task<DashboardViewModel> GetDashboardViewModelAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ArgumentException("User not found", nameof(userId));
            }

            var participations = await _participationRepository.GetByUserAsync(userId);
            var projectParticipations = participations.Select(p => new ProjectParticipationViewModel
            {
                ProjectId = p.ProjectId,
                ProjectName = p.Project.Name,
                TotalCapital = p.Project.TotalCapital,
                PercentageShare = p.PercentageShare,
                InvestmentValue = p.InvestmentValue,
                CreatedAt = p.CreatedAt
            }).ToList();

            return new DashboardViewModel
            {
                User = user,
                ProjectParticipations = projectParticipations,
                TotalInvestmentValue = projectParticipations.Sum(p => p.InvestmentValue),
                TotalProjects = projectParticipations.Count
            };
        }
    }
} 