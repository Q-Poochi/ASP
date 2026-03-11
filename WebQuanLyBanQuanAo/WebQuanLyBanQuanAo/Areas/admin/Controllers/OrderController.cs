using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using X.PagedList;


namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    /*[Authorize(Roles = "Admin,Employee")]*/ // Hoặc [Authorize] nếu chưa phân quyền
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách đơn hàng
        public IActionResult Index(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 10;

            var items = _context.TbOrders
                .OrderByDescending(x => x.OrderDate) // Đơn mới nhất lên đầu
                .ToList();

            // Phân trang
            var pagedList = items.ToPagedList(pageNumber, pageSize);

            return View(pagedList);
        }

        // 2. Xem chi tiết đơn hàng
        public async Task<IActionResult> View(int id)
        {
            var item = await _context.TbOrders
                .Include(x => x.TbOrderDetails) // Kèm chi tiết sản phẩm
                .FirstOrDefaultAsync(x => x.OrderID == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // 3. Cập nhật trạng thái đơn hàng (Dùng cho nút Lưu trong trang chi tiết)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, int trangthai)
        {
            var item = await _context.TbOrders.FindAsync(id);
            if (item != null)
            {
                _context.TbOrders.Attach(item);

                // Logic cập nhật trạng thái
                switch (trangthai)
                {
                    case 1:
                        item.OrderStatus = "Pending"; // Chờ xử lý
                        break;
                    case 2:
                        item.OrderStatus = "Confirmed"; // Đã xác nhận
                        item.ConfirmedDate = DateTime.Now;
                        break;
                    case 3:
                        item.OrderStatus = "Shipping"; // Đang giao
                        item.ShippedDate = DateTime.Now;
                        break;
                    case 4:
                        item.OrderStatus = "Delivered"; // Hoàn thành
                        item.DeliveredDate = DateTime.Now;
                        item.PaymentStatus = "Paid"; // Giao xong thì mặc định là đã thanh toán
                        break;
                    case 5:
                        item.OrderStatus = "Cancelled"; // Hủy
                        item.CancelledDate = DateTime.Now;
                        break;
                }

                _context.Entry(item).Property(x => x.OrderStatus).IsModified = true;
                _context.Entry(item).Property(x => x.PaymentStatus).IsModified = true;
                _context.Entry(item).Property(x => x.ConfirmedDate).IsModified = true;
                _context.Entry(item).Property(x => x.ShippedDate).IsModified = true;
                _context.Entry(item).Property(x => x.DeliveredDate).IsModified = true;
                _context.Entry(item).Property(x => x.CancelledDate).IsModified = true;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cập nhật trạng thái thành công" });
            }

            return Json(new { success = false, message = "Lỗi cập nhật" });
        }
    }
}