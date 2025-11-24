using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    [Route("admin/sizemanage/[action]/{id?}")]
    public class SizeManageController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;

        public SizeManageController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }

        // ========== INDEX ==========
        public IActionResult Index()
        {
            var items = _dbconnect.TbSizeManages
                .OrderBy(x => x.SortOrder)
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
        public async Task<IActionResult> Add(TbSizeManage model)
        {
            if (ModelState.IsValid)
            {
                _dbconnect.TbSizeManages.Add(model);
                await _dbconnect.SaveChangesAsync();

                TempData["Success"] = "Thêm size thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========== EDIT - GET ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _dbconnect.TbSizeManages.Find(id);
            if (item == null)
            {
                TempData["Error"] = "Không tìm thấy size!";
                return RedirectToAction("Index");
            }
            return View(item);
        }

        // ========== EDIT - POST ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TbSizeManage model)
        {
            if (ModelState.IsValid)
            {
                _dbconnect.Update(model);
                await _dbconnect.SaveChangesAsync();

                TempData["Success"] = "Cập nhật size thành công!";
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
                var item = _dbconnect.TbSizeManages.Find(id);
                if (item == null)
                    return Json(new { success = false, message = "Không tìm thấy size!" });

                // Kiểm tra xem có ProductDetail nào đang dùng không
                var isUsed = _dbconnect.TbDetailProducts.Any(x => x.SizeID == id);
                if (isUsed)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Size này đang được sử dụng trong sản phẩm, không thể xóa!"
                    });
                }

                _dbconnect.TbSizeManages.Remove(item);
                await _dbconnect.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa size thành công!" });
            }
            catch
            {
                return Json(new { success = false, message = "Có lỗi xảy ra!" });
            }
        }
    }
}