

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("TbProductReview")]
    public class TbProductReview
    {
        [Key]
        public int ReviewID { get; set; }

        // Sản phẩm được đánh giá
        [Required]
        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual TbProduct? Product { get; set; }

        // Người đánh giá
        public string? UserID { get; set; } // Nullable nếu cho phép guest review
        [ForeignKey("UserID")]
        public virtual ApplicationUser? User { get; set; }

        // Đơn hàng liên quan (để verify đã mua)
        public int? OrderID { get; set; }
        [ForeignKey("OrderID")]
        public virtual TbOrder? Order { get; set; }

        // Thông tin đánh giá
        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá từ 1-5 sao")]
        public int Rating { get; set; } // 1-5 sao

        [StringLength(100)]
        public string? ReviewTitle { get; set; } // Tiêu đề ngắn (optional)

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
        [StringLength(2000)]
        public string ReviewContent { get; set; } = string.Empty;

        // Thông tin người đánh giá (nếu không đăng nhập)
        [StringLength(100)]
        public string? ReviewerName { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? ReviewerEmail { get; set; }

        // Hình ảnh đánh giá (optional)
        [StringLength(500)]
        public string? ReviewImages { get; set; } // JSON array: ["img1.jpg", "img2.jpg"]

        // Trạng thái
        public bool IsVerifiedPurchase { get; set; } // Đã mua hàng chưa
        public bool IsApproved { get; set; } // Admin duyệt chưa
        public bool IsActive { get; set; } = true;

        // Helpful votes
        public int HelpfulCount { get; set; } = 0; // Số người thấy hữu ích
        public int NotHelpfulCount { get; set; } = 0;

        // Reply từ shop (optional)
        [StringLength(1000)]
        public string? ShopReply { get; set; }
        public DateTime? ShopReplyDate { get; set; }
        public string? ShopReplyBy { get; set; }

        // Timestamps
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }
}