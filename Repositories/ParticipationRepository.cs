using Microsoft.EntityFrameworkCore;
using FinancialTracker.Data;
using FinancialTracker.Models;

namespace FinancialTracker.Repositories
{
    public class ParticipationRepository : IParticipationRepository
    {
        private readonly ApplicationDbContext _context;

        public ParticipationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Participation?> GetByUserAndProjectAsync(string userId, int projectId)
        {
            return await _context.Participations
                .Include(p => p.User)
                .Include(p => p.Project)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ProjectId == projectId);
        }

        public async Task<IEnumerable<Participation>> GetByUserAsync(string userId)
        {
            return await _context.Participations
                .Include(p => p.Project)
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Participation>> GetByProjectAsync(int projectId)
        {
            return await _context.Participations
                .Include(p => p.User)
                .Where(p => p.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<Participation> CreateAsync(Participation participation)
        {
            _context.Participations.Add(participation);
            await _context.SaveChangesAsync();
            return participation;
        }

        public async Task<Participation> UpdateAsync(Participation participation)
        {
            _context.Participations.Update(participation);
            await _context.SaveChangesAsync();
            return participation;
        }

        public async Task DeleteAsync(string userId, int projectId)
        {
            var participation = await _context.Participations
                .FirstOrDefaultAsync(p => p.UserId == userId && p.ProjectId == projectId);
            
            if (participation != null)
            {
                _context.Participations.Remove(participation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(string userId, int projectId)
        {
            return await _context.Participations
                .AnyAsync(p => p.UserId == userId && p.ProjectId == projectId);
        }
    }
} 