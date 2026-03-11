using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using X.PagedList; // Thư viện phân trang

namespace WebQuanLyBanQuanAo.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper: Lấy UserID hiện tại (Dạng chuỗi của Identity)
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // ==========================================================
        // 1. TRANG DANH SÁCH YÊU THÍCH
        // ==========================================================
        public async Task<IActionResult> Index(int? page)
        {
            // Kiểm tra đăng nhập
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Wishlist" });
            }

            var userId = GetUserId();

            // Lấy dữ liệu + Nạp thông tin sản phẩm + Nạp chi tiết biến thể (để tính giá)
            var items = _context.TbUserWishlists
                .Include(x => x.Product)                        // 1. Nạp bảng Product (Cha)
                    .ThenInclude(p => p.TbDetailProducts)       // 2. Nạp tiếp bảng DetailProducts (Con) -> QUAN TRỌNG ĐỂ LẤY GIÁ
                .Where(x => x.UserID == userId)
                .OrderByDescending(x => x.CreateDate);

            // Cấu hình phân trang
            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(await items.ToPagedListAsync(pageNumber, pageSize));
        }

        // ==========================================================
        // 2. THÊM / XÓA NHANH (Toggle - Dùng cho nút Tim ở trang chủ)
        // ==========================================================
        [HttpPost]
        public async Task<IActionResult> Toggle(int productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để lưu sản phẩm!", requireLogin = true });
            }

            var userId = GetUserId();

            // Kiểm tra xem sản phẩm đã có trong wishlist chưa
            var existingItem = await _context.TbUserWishlists
                .FirstOrDefaultAsync(x => x.UserID == userId && x.ProductID == productId);

            if (existingItem != null)
            {
                // Nếu có rồi -> Xóa (Bỏ thích)
                _context.TbUserWishlists.Remove(existingItem);
                await _context.SaveChangesAsync();
                return Json(new { success = true, status = "removed", message = "Đã bỏ thích sản phẩm" });
            }
            else
            {
                // Nếu chưa có -> Thêm mới
                var newItem = new TbUserWishlist
                {
                    UserID = userId,
                    ProductID = productId,
                    CreateDate = DateTime.Now
                };
                _context.TbUserWishlists.Add(newItem);
                await _context.SaveChangesAsync();
                return Json(new { success = true, status = "added", message = "Đã thêm vào yêu thích" });
            }
        }

        // ==========================================================
        // 3. XÓA KHỎI DANH SÁCH (Dùng cho nút X ở trang Wishlist)
        // ==========================================================
        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _context.TbUserWishlists.FindAsync(id);
            if (item != null)
            {
                _context.TbUserWishlists.Remove(item);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Đã xóa thành công" });
            }
            return Json(new { success = false, message = "Sản phẩm không tồn tại hoặc đã bị xóa" });
        }

        // ==========================================================
        // 4. LẤY SỐ LƯỢNG (Dùng để hiển thị badge đỏ trên Header)
        // ==========================================================
        [HttpGet]
        public IActionResult GetCount()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { count = 0 });
            }

            var userId = GetUserId();
            var count = _context.TbUserWishlists.Count(x => x.UserID == userId);

            return Json(new { count = count });
        }
    }
}