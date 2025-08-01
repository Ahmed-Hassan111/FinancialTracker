using Microsoft.EntityFrameworkCore;
using FinancialTracker.Data;
using FinancialTracker.Models;

namespace FinancialTracker.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationUser?> GetByIdAsync(string id)
        {
            return await _context.Users
                .Include(u => u.Participations)
                .ThenInclude(p => p.Project)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Participations)
                .ThenInclude(p => p.Project)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
        {
            return await _context.Users
                .Include(u => u.Participations)
                .ThenInclude(p => p.Project)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsersInProjectAsync(int projectId)
        {
            return await _context.Users
                .Include(u => u.Participations.Where(p => p.ProjectId == projectId))
                .ThenInclude(p => p.Project)
                .Where(u => u.Participations.Any(p => p.ProjectId == projectId))
                .ToListAsync();
        }

        public async Task<ApplicationUser> CreateAsync(ApplicationUser user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<ApplicationUser> UpdateAsync(ApplicationUser user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task DeleteAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }
    }
} 