using System.ComponentModel.DataAnnotations;

namespace EcommerceWebAppProject.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? State { get; set; }

        [RegularExpression(@"^\d{6}$",
            ErrorMessage = "Enter a valid 6-digit pincode.")]
        public string? Pincode { get; set; }
    }
}