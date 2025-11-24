using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    // ========== 1. TbUser ==========
    [Table("tb_User")]
    public class TbUser
    {
        public TbUser()
        {
            UserAddresses = new HashSet<TbUserAddress>();
            Wishlists = new HashSet<TbUserWishlist>();
            Reviews = new HashSet<TbUserReview>();
            Notifications = new HashSet<TbUserNotification>();
            Orders = new HashSet<TbOrder>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        // Thông tin đăng nhập
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordSalt { get; set; }

        // Thông tin cá nhân
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(500)]
        public string? Avatar { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateOfBirth { get; set; }

        // Địa chỉ mặc định
        [StringLength(500)]
        public string? DefaultAddress { get; set; }

        [StringLength(100)]
        public string? DefaultWard { get; set; }

        [StringLength(100)]
        public string? DefaultDistrict { get; set; }

        [StringLength(100)]
        public string? DefaultProvince { get; set; }

        // Vai trò và trạng thái
        public int? RoleID { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsEmailConfirmed { get; set; } = false;

        [StringLength(255)]
        public string? EmailConfirmationToken { get; set; }

        // Reset mật khẩu
        [StringLength(255)]
        public string? PasswordResetToken { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? PasswordResetTokenExpiry { get; set; }

        // Bảo mật
        [Column(TypeName = "datetime")]
        public DateTime? LastLoginDate { get; set; }

        public int FailedLoginAttempts { get; set; } = 0;

        [Column(TypeName = "datetime")]
        public DateTime? LockoutEndDate { get; set; }

        // Audit
        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation properties
        [ForeignKey("RoleID")]
        public virtual TbRole? Role { get; set; }

        public virtual ICollection<TbUserAddress> UserAddresses { get; set; }
        public virtual ICollection<TbUserWishlist> Wishlists { get; set; }
        public virtual ICollection<TbUserReview> Reviews { get; set; }
        public virtual ICollection<TbUserNotification> Notifications { get; set; }
        public virtual ICollection<TbOrder> Orders { get; set; }

        // Computed properties
        [NotMapped]
        public bool IsLockedOut
        {
            get
            {
                return LockoutEndDate.HasValue && LockoutEndDate > DateTime.Now;
            }
        }
    }
}