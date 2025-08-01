using System.ComponentModel.DataAnnotations;

namespace FinancialTracker.Models
{
    public class Participation
    {
        public string UserId { get; set; } = string.Empty;
        public int ProjectId { get; set; }

        [Required]
        [Range(0.01, 100, ErrorMessage = "Percentage share must be between 0.01 and 100")]
        [Display(Name = "Percentage Share")]
        public decimal PercentageShare { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual Project Project { get; set; } = null!;

        // Computed properties
        public decimal InvestmentValue => Project.TotalCapital * PercentageShare / 100;
    }
} 