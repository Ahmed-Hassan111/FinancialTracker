using FinancialTracker.Models;

namespace FinancialTracker.Repositories
{
    public interface IParticipationRepository
    {
        Task<Participation?> GetByUserAndProjectAsync(string userId, int projectId);
        Task<IEnumerable<Participation>> GetByUserAsync(string userId);
        Task<IEnumerable<Participation>> GetByProjectAsync(int projectId);
        Task<Participation> CreateAsync(Participation participation);
        Task<Participation> UpdateAsync(Participation participation);
        Task DeleteAsync(string userId, int projectId);
        Task<bool> ExistsAsync(string userId, int projectId);
    }
} 