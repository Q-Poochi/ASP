using System.ComponentModel.DataAnnotations;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Models.ViewModels
{
    public class CheckoutViewModel
    {
        public TbCart? Cart { get; set; }

        [Required(ErrorMessage = "Please enter your full name")]
        [Display(Name = "Full Name")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Please enter your phone number")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string? CustomerPhone { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        [Display(Name = "Email Address")]
        public string? CustomerEmail { get; set; }

        [Required(ErrorMessage = "Please enter shipping address")]
        [Display(Name = "Shipping Address")]
        public string? ShippingAddress { get; set; }

        [Display(Name = "Ward")]
        public string? Ward { get; set; }

        [Display(Name = "District")]
        public string? District { get; set; }

        [Display(Name = "Province/City")]
        public string? Province { get; set; }

        [Display(Name = "Order Note")]
        public string? Note { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string? PaymentMethod { get; set; }

        public decimal ShippingFee { get; set; } = 30000;

        // Calculated Properties
        public decimal SubTotal => Cart?.TotalAmount ?? 0;
        public decimal TotalAmount => SubTotal + ShippingFee;
    }
}