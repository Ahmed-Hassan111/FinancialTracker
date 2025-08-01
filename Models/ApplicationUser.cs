using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FinancialTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        public decimal CurrentBalance { get; set; } = 0;

        // Navigation properties
        public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();

        // Computed properties
        public decimal TotalInvestmentValue
        {
            get
            {
                return Participations?.Sum(p => p.Project.TotalCapital * p.PercentageShare / 100) ?? 0;
            }
        }
    }
} 