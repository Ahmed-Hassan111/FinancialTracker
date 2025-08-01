using FinancialTracker.Models;

namespace FinancialTracker.Services
{
    public interface IProjectService
    {
        Task<Project?> GetProjectByIdAsync(int id);
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<IEnumerable<Project>> GetProjectsByUserAsync(string userId);
        Task<Project> CreateProjectAsync(Project project);
        Task<Project> UpdateProjectAsync(Project project);
        Task DeleteProjectAsync(int id);
        Task<bool> ProjectExistsAsync(int id);
        Task<bool> AddUserToProjectAsync(string userId, int projectId, decimal percentageShare);
        Task<bool> RemoveUserFromProjectAsync(string userId, int projectId);
        Task<bool> UpdateUserShareAsync(string userId, int projectId, decimal newPercentageShare);

    }
} 