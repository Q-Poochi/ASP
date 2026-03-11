using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    public class DiscountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DiscountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách mã giảm giá
        public ActionResult Index()
        {
            var items = _context.TbDiscounts.OrderByDescending(x => x.DiscountID).ToList();
            return View(items);
        }

        // 2. Thêm mới - GET
        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        // 3. Thêm mới - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(TbDiscount model)
        {
            if (ModelState.IsValid)
            {
                model.UsedCount = 0; // Mặc định chưa có ai dùng
                _context.TbDiscounts.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // 4. Sửa - GET
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var item = _context.TbDiscounts.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 5. Sửa - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TbDiscount model)
        {
            if (ModelState.IsValid)
            {
                // Cập nhật thông tin
                _context.TbDiscounts.Update(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // 6. Xóa
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = _context.TbDiscounts.Find(id);
            if (item != null)
            {
                _context.TbDiscounts.Remove(item);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}