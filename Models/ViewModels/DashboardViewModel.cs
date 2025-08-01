namespace FinancialTracker.Models.ViewModels
{
    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<ProjectParticipationViewModel> ProjectParticipations { get; set; } = new();
        public decimal TotalInvestmentValue { get; set; }
        public int TotalProjects { get; set; }
    }

    public class ProjectParticipationViewModel
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal TotalCapital { get; set; }
        public decimal PercentageShare { get; set; }
        public decimal InvestmentValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
} 