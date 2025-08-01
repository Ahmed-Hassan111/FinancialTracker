using System.ComponentModel.DataAnnotations;

namespace FinancialTracker.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Currency)]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total capital must be greater than 0")]
        public decimal TotalCapital { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();

        // Computed properties
        public decimal TotalAllocatedPercentage
        {
            get
            {
                return Participations?.Sum(p => p.PercentageShare) ?? 0;
            }
        }

        public bool IsFullyAllocated => TotalAllocatedPercentage >= 100;
    }
} 