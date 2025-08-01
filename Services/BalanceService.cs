using FinancialTracker.Models;
using FinancialTracker.Repositories;

namespace FinancialTracker.Services
{
    public class BalanceService : IBalanceService
    {
        private readonly IUserRepository _userRepository;
        private readonly IParticipationRepository _participationRepository;

        public BalanceService(
            IUserRepository userRepository,
            IParticipationRepository participationRepository)
        {
            _userRepository = userRepository;
            _participationRepository = participationRepository;
        }

        public async Task<decimal> GetUserBalanceAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user?.CurrentBalance ?? 0;
        }

        public async Task<bool> UpdateUserBalanceAsync(string userId, decimal newBalance)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.CurrentBalance = newBalance;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<decimal> CalculateUserTotalInvestmentValueAsync(string userId)
        {
            var participations = await _participationRepository.GetByUserAsync(userId);
            return participations.Sum(p => p.InvestmentValue);
        }

        public async Task<Dictionary<string, decimal>> GetAllUserBalancesAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.ToDictionary(u => u.Id, u => u.CurrentBalance);
        }
    }
} 