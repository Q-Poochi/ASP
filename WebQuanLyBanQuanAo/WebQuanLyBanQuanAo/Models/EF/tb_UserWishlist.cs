using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models; // Dùng để gọi ApplicationUser

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_UserWishlist")]
    public class TbUserWishlist
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WishlistID { get; set; }

        [Required]
        public string UserID { get; set; } // Kiểu chuỗi để khớp với AspNetUsers

        [Required]
        public int ProductID { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; } = DateTime.Now;

        // Khóa ngoại trỏ đến bảng User chuẩn của Identity
        [ForeignKey("UserID")]
        public virtual ApplicationUser? User { get; set; }

        // Khóa ngoại trỏ đến bảng Sản phẩm
        [ForeignKey("ProductID")]
        public virtual TbProduct? Product { get; set; }
    }
}