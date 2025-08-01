using Microsoft.EntityFrameworkCore;
using FinancialTracker.Data;
using FinancialTracker.Models;

namespace FinancialTracker.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Participations)
                .ThenInclude(part => part.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Participations)
                .ThenInclude(part => part.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserAsync(string userId)
        {
            return await _context.Projects
                .Include(p => p.Participations.Where(part => part.UserId == userId))
                .ThenInclude(part => part.User)
                .Where(p => p.Participations.Any(part => part.UserId == userId))
                .ToListAsync();
        }

        public async Task<Project> CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<Project> UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Projects.AnyAsync(p => p.Id == id);
        }
    }
} 