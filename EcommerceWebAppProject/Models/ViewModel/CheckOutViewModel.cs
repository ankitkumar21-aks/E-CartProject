
using EcommerceWebAppProject.Models;
using System.ComponentModel.DataAnnotations;

namespace EcommerceWebAppProject.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{6}$",
            ErrorMessage = "Enter a valid 6-digit pincode.")]
        public string Pincode { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        public List<CartItem> CartItems { get; set; }
            = new();

        public decimal Subtotal =>
            CartItems.Sum(x => x.Price * x.Quantity);

        public decimal Shipping =>
            Subtotal >= 500 || Subtotal == 0
                ? 0
                : 50;

        public decimal GrandTotal =>
            Subtotal + Shipping;
    }
}