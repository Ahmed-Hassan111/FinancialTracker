using FinancialTracker.Models;

namespace FinancialTracker.Services
{
    public interface IBalanceService
    {
        Task<decimal> GetUserBalanceAsync(string userId);
        Task<bool> UpdateUserBalanceAsync(string userId, decimal newBalance);
        Task<decimal> CalculateUserTotalInvestmentValueAsync(string userId);
        Task<Dictionary<string, decimal>> GetAllUserBalancesAsync();
    }
} 