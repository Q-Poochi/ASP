using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string? FullName { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual ICollection<TbCart>? TbCarts { get; set; }
        public virtual ICollection<TbOrder>? TbOrders { get; set; }
    }
}