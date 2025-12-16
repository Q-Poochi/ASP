using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using WebQuanLyBanQuanAo.Models.ViewModels;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class DetailController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DetailController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ==========================================
        // 1. MAIN ACTION: TRANG CHI TIẾT SẢN PHẨM
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            // 1. Tách ProductId từ Slug
            var parts = id.Split('-');
            if (parts.Length == 0 || !int.TryParse(parts[^1], out int productId))
            {
                return NotFound();
            }

            // 2. Load thông tin sản phẩm cơ bản
            var product = await _db.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbProductImages)
                .Include(x => x.TbDetailProducts).ThenInclude(d => d.Size)
                .Include(x => x.TbDetailProducts).ThenInclude(d => d.Color)
                .Include(x => x.TbDetailProducts).ThenInclude(d => d.ProductImages) // ✅ Thêm dòng này để load ảnh variant
                .FirstOrDefaultAsync(x => x.Id == productId && x.IsActive);

            if (product == null) return NotFound();

            // 3. Xử lý Reviews & Rating
            await LoadProductReviewsAsync(productId);

            // 4. Load danh sách Size & Color có sẵn
            var variants = product.TbDetailProducts.Where(x => x.IsActive && x.Quantity > 0).ToList();

            ViewBag.AvailableSizes = variants
                .Where(x => x.Size != null)
                .Select(x => x.Size)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            ViewBag.AvailableColors = variants
                .Where(x => x.Color != null)
                .Select(x => x.Color)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            return View(product);
        }

        // ==========================================
        // 2. API ACTION: LẤY GIÁ, TỒN KHO & ẢNH (AJAX)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetVariantDetails(int productId, int sizeId, int colorId)
        {
            // ✅ Include ProductImages để lấy ảnh variant
            var variant = await _db.TbDetailProducts
                .Include(d => d.ProductImages)
                .Include(d => d.Product) // ✅ Include Product để fallback ảnh chính
                .FirstOrDefaultAsync(d => d.ProductID == productId
                                       && d.SizeID == sizeId
                                       && d.ColorID == colorId);

            if (variant == null || variant.Quantity <= 0)
            {
                return Json(new { success = false, message = "Hết hàng" });
            }

            decimal originalPrice = variant.PriceAdjustment.GetValueOrDefault();
            decimal finalPrice = variant.FinalPrice;
            bool isSale = variant.IsOnSale && (finalPrice < originalPrice);

            // ✅ Lấy ảnh chính của variant
            string mainImage = GetVariantMainImage(variant);

            return Json(new
            {
                success = true,
                variantId = variant.Id,
                quantity = variant.Quantity,
                finalPrice = finalPrice,
                originalPrice = originalPrice,
                isSale = isSale,
                mainImage = mainImage // ✅ Trả về ảnh
            });
        }

        // ==========================================
        // 3. PRIVATE HELPER METHODS
        // ==========================================

        /// <summary>
        /// Lấy ảnh chính của variant (theo màu)
        /// </summary>
        private string GetVariantMainImage(TbDetailProduct variant)
        {
            // 1. Ưu tiên: Ảnh default của variant
            var defaultImage = variant.ProductImages?
                .FirstOrDefault(x => x.IsDefault && !string.IsNullOrEmpty(x.Image));

            if (defaultImage != null)
                return defaultImage.Image;

            // 2. Nếu không có ảnh default, lấy ảnh đầu tiên của variant
            var firstImage = variant.ProductImages?
                .OrderBy(x => x.SortOrder)
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.Image));

            if (firstImage != null)
                return firstImage.Image;

            // 3. Fallback: Ảnh chính của sản phẩm
            return variant.Product?.Image ?? "/Content/Images/default.png";
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Tách logic Review ra hàm riêng
        private async Task LoadProductReviewsAsync(int productId)
        {
            var userId = GetUserId();

            // A. Lấy 10 review mới nhất
            var rawReviews = await _db.TbProductReviews
                .Where(r => r.ProductID == productId && r.IsApproved && r.IsActive)
                .OrderByDescending(r => r.CreatedDate)
                .Take(10)
                .ToListAsync();

            var reviewViewModels = rawReviews.Select(r => new ProductReviewDisplayViewModel
            {
                ReviewID = r.ReviewID,
                ProductID = r.ProductID,
                UserName = r.ReviewerName ?? "Ẩn danh",
                Rating = r.Rating,
                ReviewTitle = r.ReviewTitle,
                ReviewContent = r.ReviewContent,
                ReviewImages = !string.IsNullOrEmpty(r.ReviewImages)
                    ? JsonSerializer.Deserialize<List<string>>(r.ReviewImages) ?? new List<string>()
                    : new List<string>(),
                IsVerifiedPurchase = r.IsVerifiedPurchase,
                CreatedDate = r.CreatedDate,
                HelpfulCount = r.HelpfulCount,
                NotHelpfulCount = r.NotHelpfulCount,
                ShopReply = r.ShopReply,
                ShopReplyDate = r.ShopReplyDate
            }).ToList();

            ViewBag.Reviews = reviewViewModels;

            // B. Tính toán thống kê
            var stats = await _db.TbProductReviews
                .Where(r => r.ProductID == productId && r.IsApproved && r.IsActive)
                .GroupBy(x => 1)
                .Select(g => new
                {
                    Count = g.Count(),
                    Average = g.Average(x => x.Rating)
                })
                .FirstOrDefaultAsync();

            ViewBag.AverageRating = stats?.Average ?? 0;
            ViewBag.TotalReviews = stats?.Count ?? 0;

            // C. Phân bổ sao
            var distMap = await _db.TbProductReviews
                .Where(r => r.ProductID == productId && r.IsApproved && r.IsActive)
                .GroupBy(r => r.Rating)
                .Select(g => new { Rating = g.Key, Count = g.Count() })
                .ToDictionaryAsync(k => k.Rating, v => v.Count);

            ViewBag.RatingDistribution = distMap;

            // D. Kiểm tra quyền Review
            bool userHasReviewed = false;
            bool userCanReview = false;

            if (!string.IsNullOrEmpty(userId))
            {
                userHasReviewed = await _db.TbProductReviews
                    .AnyAsync(r => r.ProductID == productId && r.UserID == userId);

                if (!userHasReviewed)
                {
                    userCanReview = await _db.TbOrderDetails
                        .AnyAsync(od => od.ProductID == productId
                                     && od.Order.UserID == userId
                                     && od.Order.OrderStatus == "Completed");
                }
            }

            ViewBag.UserHasReviewed = userHasReviewed;
            ViewBag.UserCanReview = userCanReview;
        }
    }
}