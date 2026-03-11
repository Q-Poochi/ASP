using System.ComponentModel.DataAnnotations;

namespace WebQuanLyBanQuanAo.Models.ViewModels
{
    public class UserProfileViewModel
    {
        public string? Id { get; set; }

        [Display(Name = "Tên đăng nhập/Email")]
        public string? Email { get; set; } // Chỉ xem, không cho sửa

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ và tên")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Địa chỉ")]
        [StringLength(500)]
        public string? Address { get; set; }
    }
}