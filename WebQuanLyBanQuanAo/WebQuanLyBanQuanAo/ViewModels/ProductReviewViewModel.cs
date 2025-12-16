

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebQuanLyBanQuanAo.Models.ViewModels
{
    public class ProductReviewViewModel
    {
        public int ProductID { get; set; }
        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn số sao")]
        [Range(1, 5, ErrorMessage = "Đánh giá từ 1-5 sao")]
        public int Rating { get; set; }

        [StringLength(100, ErrorMessage = "Tiêu đề tối đa 100 ký tự")]
        public string? ReviewTitle { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Nội dung từ 10-2000 ký tự")]
        public string ReviewContent { get; set; } = string.Empty;

        // Nếu chưa đăng nhập
        [StringLength(100)]
        public string? ReviewerName { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? ReviewerEmail { get; set; }

        // Upload images (tối đa 5 ảnh)
        public List<IFormFile>? Images { get; set; }
    }

    // ViewModel để hiển thị danh sách reviews
    public class ProductReviewDisplayViewModel
    {
        public int ReviewID { get; set; }
        public int ProductID { get; set; }
        public string? UserName { get; set; }
        public int Rating { get; set; }
        public string? ReviewTitle { get; set; }
        public string ReviewContent { get; set; } = string.Empty;
        public List<string>? ReviewImages { get; set; }
        public bool IsVerifiedPurchase { get; set; }
        public DateTime CreatedDate { get; set; }
        public int HelpfulCount { get; set; }
        public int NotHelpfulCount { get; set; }
        public string? ShopReply { get; set; }
        public DateTime? ShopReplyDate { get; set; }
    }

    // ViewModel cho trang chi tiết sản phẩm
    public class ProductWithReviewsViewModel
    {
        public WebQuanLyBanQuanAo.Models.EF.TbProduct Product { get; set; } = null!;

        // Statistics
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new(); // {5: 10, 4: 5, ...}

        // Reviews list
        public List<ProductReviewDisplayViewModel> Reviews { get; set; } = new();

        // User đã review chưa
        public bool UserHasReviewed { get; set; }
        public bool UserCanReview { get; set; } // Đã mua hàng chưa
    }
}