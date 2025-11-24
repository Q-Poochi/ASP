using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    [Route("admin/colormanage/[action]/{id?}")]
    public class ColorManageController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;

        public ColorManageController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }

        // ========== INDEX ==========
        public IActionResult Index()
        {
            var items = _dbconnect.TbColorManages
                .OrderBy(x => x.ColorName)
                .ToList();
            return View(items);
        }

        // ========== ADD - GET ==========
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // ========== ADD - POST ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TbColorManage model)
        {
            if (ModelState.IsValid)
            {
                _dbconnect.TbColorManages.Add(model);
                await _dbconnect.SaveChangesAsync();

                TempData["Success"] = "Thêm màu thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========== EDIT - GET ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _dbconnect.TbColorManages.Find(id);
            if (item == null)
            {
                TempData["Error"] = "Không tìm thấy màu!";
                return RedirectToAction("Index");
            }
            return View(item);
        }

        // ========== EDIT - POST ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TbColorManage model)
        {
            if (ModelState.IsValid)
            {
                _dbconnect.Update(model);
                await _dbconnect.SaveChangesAsync();

                TempData["Success"] = "Cập nhật màu thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========== DELETE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = _dbconnect.TbColorManages.Find(id);
                if (item == null)
                    return Json(new { success = false, message = "Không tìm thấy màu!" });

                // Kiểm tra xem có ProductDetail nào đang dùng không
                var isUsed = _dbconnect.TbDetailProducts.Any(x => x.ColorID == id);
                if (isUsed)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Màu này đang được sử dụng trong sản phẩm, không thể xóa!"
                    });
                }

                _dbconnect.TbColorManages.Remove(item);
                await _dbconnect.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa màu thành công!" });
            }
            catch
            {
                return Json(new { success = false, message = "Có lỗi xảy ra!" });
            }
        }
    }
}