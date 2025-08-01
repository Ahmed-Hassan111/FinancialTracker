using FinancialTracker.Models;
using FinancialTracker.Models.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace FinancialTracker.Services
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<IdentityResult> CreateUserAsync(CreateUserViewModel model);
        Task<bool> UpdateUserAsync(UserEditViewModel model);
        Task<bool> DeleteUserAsync(string id);
        Task<List<string>> GetAllRolesAsync();
        Task<string?> GetUserRoleAsync(ApplicationUser user);
        Task<bool> UserExistsAsync(string id);
        Task<DashboardViewModel> GetDashboardViewModelAsync(string userId);
    }
} 