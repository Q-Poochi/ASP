using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize(Roles = "Admin")]
    public class ReviewManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ReviewManagement
        public async Task<IActionResult> Index(string status = "pending", int page = 1)
        {
            int pageSize = 20;
            var query = _context.TbProductReviews.Include(r => r.Product).Include(r => r.User).AsQueryable();

            query = status.ToLower() switch
            {
                "pending" => query.Where(r => !r.IsApproved && r.IsActive),
                "approved" => query.Where(r => r.IsApproved && r.IsActive),
                "rejected" => query.Where(r => !r.IsActive),
                _ => query
            };

            var totalReviews = await query.CountAsync();
            var reviews = await query.OrderByDescending(r => r.CreatedDate)
                                     .Skip((page - 1) * pageSize)
                                     .Take(pageSize).ToListAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalReviews / (double)pageSize);
            ViewBag.TotalReviews = totalReviews;
            ViewBag.PendingCount = await _context.TbProductReviews.CountAsync(r => !r.IsApproved && r.IsActive);
            ViewBag.ApprovedCount = await _context.TbProductReviews.CountAsync(r => r.IsApproved && r.IsActive);
            ViewBag.RejectedCount = await _context.TbProductReviews.CountAsync(r => !r.IsActive);

            return View("Index", reviews); // Chỉ định rõ view name
        }

        public async Task<IActionResult> Details(int id)
        {
            var review = await _context.TbProductReviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewID == id);

            if (review == null) return NotFound();

            return View("Details", review); // Chỉ định rõ view name
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _context.TbProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false, message = "Không tìm thấy review" });

            review.IsApproved = true;
            review.IsActive = true;
            review.ModifiedDate = DateTime.Now;
            review.ModifiedBy = User.Identity?.Name ?? "Admin";

            await _context.SaveChangesAsync();
            await UpdateProductAverageRating(review.ProductID);

            return Json(new { success = true, message = "Đã duyệt thành công!" });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var review = await _context.TbProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false });

            review.IsApproved = false;
            review.IsActive = false;
            review.ModifiedDate = DateTime.Now;
            review.ModifiedBy = User.Identity?.Name ?? "Admin";

            await _context.SaveChangesAsync();
            await UpdateProductAverageRating(review.ProductID);

            return Json(new { success = true, message = "Đã từ chối review!" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.TbProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false });

            int productId = review.ProductID;
            _context.TbProductReviews.Remove(review);
            await _context.SaveChangesAsync();
            await UpdateProductAverageRating(productId);

            return Json(new { success = true, message = "Đã xóa vĩnh viễn!" });
        }

        [HttpPost]
        public async Task<IActionResult> Reply(int id, string replyContent)
        {
            var review = await _context.TbProductReviews.FindAsync(id);
            if (review == null) return Json(new { success = false, message = "Không tìm thấy review" });

            review.ShopReply = replyContent;
            review.ShopReplyBy = User.Identity?.Name ?? "Admin";
            review.ShopReplyDate = DateTime.Now;
            review.ModifiedDate = DateTime.Now;
            review.ModifiedBy = User.Identity?.Name ?? "Admin";

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã gửi phản hồi!" });
        }

        [HttpPost]
        public async Task<IActionResult> BulkApprove([FromBody] List<int> reviewIds)
        {
            var reviews = await _context.TbProductReviews.Where(r => reviewIds.Contains(r.ReviewID)).ToListAsync();
            foreach (var r in reviews)
            {
                r.IsApproved = true;
                r.IsActive = true;
                r.ModifiedBy = User.Identity?.Name ?? "Admin";
                r.ModifiedDate = DateTime.Now;
            }
            await _context.SaveChangesAsync();

            var productIds = reviews.Select(r => r.ProductID).Distinct();
            foreach (var pid in productIds) await UpdateProductAverageRating(pid);

            return Json(new { success = true, message = $"Đã duyệt {reviews.Count} review" });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateReview(TbProductReview model)
        {
            ModelState.Remove("CreatedDate");
            ModelState.Remove("ModifiedDate");
            ModelState.Remove("ModifiedBy");

            if (!ModelState.IsValid) return Json(new { success = false, message = "Dữ liệu thiếu hoặc sai định dạng" });

            try
            {
                model.CreatedDate = DateTime.Now;
                model.IsActive = true;
                model.HelpfulCount = 0;

                if (model.Rating >= 4)
                {
                    model.IsApproved = true;
                    model.ModifiedBy = "AutoSystem";
                }
                else
                {
                    model.IsApproved = false;
                }

                _context.TbProductReviews.Add(model);
                await _context.SaveChangesAsync();

                if (model.IsApproved)
                {
                    await UpdateProductAverageRating(model.ProductID);
                }

                return Json(new { success = true, message = model.IsApproved ? "Đánh giá đã được đăng!" : "Đánh giá đang chờ kiểm duyệt." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        private async Task UpdateProductAverageRating(int productId)
        {
            var approvedReviews = await _context.TbProductReviews
                .Where(r => r.ProductID == productId && r.IsApproved && r.IsActive)
                .ToListAsync();

            var product = await _context.TbProducts.FindAsync(productId);
            if (product != null)
            {
                if (approvedReviews.Any())
                {
                    product.AverageRating = Math.Round(approvedReviews.Average(r => r.Rating), 1);
                    product.TotalReviews = approvedReviews.Count;
                }
                else
                {
                    product.AverageRating = 0;
                    product.TotalReviews = 0;
                }
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}