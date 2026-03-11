using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Controllers
{
    [Authorize] // Bắt buộc phải đăng nhập mới vào được Controller này
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách đơn hàng
        public async Task<IActionResult> Index()
        {
            // Lấy ID của user đang đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await _context.TbOrders
                .Where(x => x.UserID == userId) // Chỉ lấy đơn của user này
                .OrderByDescending(x => x.OrderDate) // Đơn mới nhất lên đầu
                .ToListAsync();

            return View(orders);
        }

        // 2. Chi tiết đơn hàng
        [Route("Orders/Details/{code}")]
        public async Task<IActionResult> Details(string code)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Lấy đơn hàng kèm theo chi tiết sản phẩm (Include)
            var order = await _context.TbOrders
                .Include(x => x.TbOrderDetails)
                .FirstOrDefaultAsync(x => x.OrderCode == code);

            if (order == null)
            {
                return NotFound();
            }

            // Bảo mật: Kiểm tra xem đơn hàng có đúng của user này không
            if (order.UserID != userId)
            {
                return RedirectToAction("AccessDenied", "Account"); // Hoặc return Forbid();
            }

            return View(order);
        }
    }
}