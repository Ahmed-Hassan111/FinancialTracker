using FinancialTracker.Models;
using FinancialTracker.Repositories;

namespace FinancialTracker.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IParticipationRepository _participationRepository;
        private readonly IUserRepository _userRepository;

        public ProjectService(
            IProjectRepository projectRepository,
            IParticipationRepository participationRepository,
            IUserRepository userRepository)
        {
            _projectRepository = projectRepository;
            _participationRepository = participationRepository;
            _userRepository = userRepository;
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _projectRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _projectRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserAsync(string userId)
        {
            return await _projectRepository.GetProjectsByUserAsync(userId);
        }

        public async Task<Project> CreateProjectAsync(Project project)
        {
            return await _projectRepository.CreateAsync(project);
        }

        public async Task<Project> UpdateProjectAsync(Project project)
        {
            return await _projectRepository.UpdateAsync(project);
        }

        public async Task DeleteProjectAsync(int id)
        {
            await _projectRepository.DeleteAsync(id);
        }

        public async Task<bool> ProjectExistsAsync(int id)
        {
            return await _projectRepository.ExistsAsync(id);
        }

        public async Task<bool> AddUserToProjectAsync(string userId, int projectId, decimal percentageShare)
        {
            // Validate inputs
            if (percentageShare <= 0 || percentageShare > 100)
            {
                return false;
            }

            // Check if user and project exist
            var user = await _userRepository.GetByIdAsync(userId);
            var project = await _projectRepository.GetByIdAsync(projectId);
            
            if (user == null || project == null)
            {
                return false;
            }

            // Check if user is already in the project
            if (await _participationRepository.ExistsAsync(userId, projectId))
            {
                return false;
            }

            // Check if adding this share would exceed 100%
            var currentTotal = project.Participations.Sum(p => p.PercentageShare);
            if (currentTotal + percentageShare > 100)
            {
                return false;
            }

            // Create participation
            var participation = new Participation
            {
                UserId = userId,
                ProjectId = projectId,
                PercentageShare = percentageShare
            };

            await _participationRepository.CreateAsync(participation);
            return true;
        }

        public async Task<bool> RemoveUserFromProjectAsync(string userId, int projectId)
        {
            if (!await _participationRepository.ExistsAsync(userId, projectId))
            {
                return false;
            }

            await _participationRepository.DeleteAsync(userId, projectId);
            return true;
        }

        public async Task<bool> UpdateUserShareAsync(string userId, int projectId, decimal newPercentageShare)
        {
            // Validate inputs
            if (newPercentageShare <= 0 || newPercentageShare > 100)
            {
                return false;
            }

            var participation = await _participationRepository.GetByUserAndProjectAsync(userId, projectId);
            if (participation == null)
            {
                return false;
            }

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                return false;
            }

            // Calculate new total excluding current user's share
            var currentTotal = project.Participations
                .Where(p => p.UserId != userId)
                .Sum(p => p.PercentageShare);

            if (currentTotal + newPercentageShare > 100)
            {
                return false;
            }

            participation.PercentageShare = newPercentageShare;
            await _participationRepository.UpdateAsync(participation);
            return true;
        }
    }
} 