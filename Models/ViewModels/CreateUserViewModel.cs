using System.ComponentModel.DataAnnotations;

namespace FinancialTracker.Models.ViewModels
{
    public class CreateUserViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Initial Balance")]
        [Range(0, double.MaxValue)]
        public decimal CurrentBalance { get; set; }

        [Required]
        public string Role { get; set; } = "User"; // "User" or "Admin"
    }

}
