// Controllers/ReviewController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using WebQuanLyBanQuanAo.Models.ViewModels;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ReviewController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /Review/Create?productId=123
        [HttpGet]
        public async Task<IActionResult> Create(int productId)
        {
            var product = await _context.TbProducts.FindAsync(productId);
            if (product == null)
                return NotFound();

            var userId = GetUserId();

            // Kiểm tra user đã review chưa
            if (userId != null)
            {
                var existingReview = await _context.TbProductReviews
                    .AnyAsync(r => r.ProductID == productId && r.UserID == userId);

                if (existingReview)
                {
                    TempData["Error"] = "Bạn đã đánh giá sản phẩm này rồi";
                    return RedirectToAction("Index", "Detail", new { id = productId });
                }
            }

            var model = new ProductReviewViewModel
            {
                ProductID = productId,
                ProductName = product.Title
            };

            return View(model);
        }

        // POST: /Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductReviewViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetUserId();

            // Nếu chưa đăng nhập, bắt buộc nhập tên và email
            if (userId == null)
            {
                if (string.IsNullOrEmpty(model.ReviewerName) || string.IsNullOrEmpty(model.ReviewerEmail))
                {
                    ModelState.AddModelError("", "Vui lòng nhập tên và email");
                    return View(model);
                }
            }

            // Kiểm tra đã mua hàng chưa (nếu đăng nhập)
            bool isVerifiedPurchase = false;
            int? orderId = null;

            if (userId != null)
            {
                var hasPurchased = await _context.TbOrderDetails
                    .Include(od => od.Order)
                    .AnyAsync(od => od.ProductID == model.ProductID
                        && od.Order.UserID == userId
                        && od.Order.OrderStatus == "Completed");

                if (hasPurchased)
                {
                    isVerifiedPurchase = true;
                    orderId = await _context.TbOrderDetails
                        .Where(od => od.ProductID == model.ProductID
                            && od.Order.UserID == userId
                            && od.Order.OrderStatus == "Completed")
                        .Select(od => od.OrderID)
                        .FirstOrDefaultAsync();
                }
            }

            // Upload images
            List<string> imageUrls = new();
            if (model.Images != null && model.Images.Any())
            {
                foreach (var image in model.Images.Take(5)) // Max 5 ảnh
                {
                    var fileName = await SaveImage(image);
                    if (!string.IsNullOrEmpty(fileName))
                        imageUrls.Add(fileName);
                }
            }

            // Tạo review
            var review = new TbProductReview
            {
                ProductID = model.ProductID,
                UserID = userId,
                OrderID = orderId,
                Rating = model.Rating,
                ReviewTitle = model.ReviewTitle,
                ReviewContent = model.ReviewContent,
                ReviewerName = userId != null ? User.Identity?.Name : model.ReviewerName,
                ReviewerEmail = userId != null ? User.FindFirstValue(ClaimTypes.Email) : model.ReviewerEmail,
                ReviewImages = imageUrls.Any() ? JsonSerializer.Serialize(imageUrls) : null,
                IsVerifiedPurchase = isVerifiedPurchase,
                IsApproved = isVerifiedPurchase, // Auto approve nếu đã mua
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.TbProductReviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
            return RedirectToAction("Index", "Detail", new { id = model.ProductID });
        }

        // GET: /Review/GetReviews?productId=123&page=1
        [HttpGet]
        public async Task<IActionResult> GetReviews(int productId, int page = 1, int pageSize = 10)
        {
            var reviewsQuery = _context.TbProductReviews
                .Where(r => r.ProductID == productId && r.IsApproved && r.IsActive)
                .OrderByDescending(r => r.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var reviewsList = await reviewsQuery.ToListAsync();

            var reviews = reviewsList.Select(r => new ProductReviewDisplayViewModel
            {
                ReviewID = r.ReviewID,
                ProductID = r.ProductID,
                UserName = r.ReviewerName ?? "Anonymous",
                Rating = r.Rating,
                ReviewTitle = r.ReviewTitle,
                ReviewContent = r.ReviewContent,
                ReviewImages = r.ReviewImages != null
                    ? JsonSerializer.Deserialize<List<string>>(r.ReviewImages)
                    : null,
                IsVerifiedPurchase = r.IsVerifiedPurchase,
                CreatedDate = r.CreatedDate,
                HelpfulCount = r.HelpfulCount,
                NotHelpfulCount = r.NotHelpfulCount,
                ShopReply = r.ShopReply,
                ShopReplyDate = r.ShopReplyDate
            }).ToList();

            return Json(new { success = true, reviews });
        }

        // POST: /Review/MarkHelpful
        [HttpPost]
        public async Task<IActionResult> MarkHelpful(int reviewId, bool isHelpful)
        {
            var review = await _context.TbProductReviews.FindAsync(reviewId);
            if (review == null)
                return Json(new { success = false, message = "Review not found" });

            if (isHelpful)
                review.HelpfulCount++;
            else
                review.NotHelpfulCount++;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                helpfulCount = review.HelpfulCount,
                notHelpfulCount = review.NotHelpfulCount
            });
        }

        // Helper method
        private async Task<string?> SaveImage(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return null;

            try
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "reviews");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                return "/uploads/reviews/" + uniqueFileName;
            }
            catch
            {
                return null;
            }
        }
    }
}