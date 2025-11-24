using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    [Route("admin/[controller]/[action]/{id?}")]
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;

        public NewsController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }

        // ========== INDEX ==========
        public IActionResult Index()
        {
            var items = _dbconnect.TbNews
                .Include(x => x.Category)
                .OrderByDescending(x => x.Id)
                .ToList();
            return View(items);
        }

        // ========== ADD ==========
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.CategoryList = new SelectList(_dbconnect.TbCategories.ToList(), "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TbNews model)
        {
            if (!string.IsNullOrEmpty(model.Title))
            {
                model.Alias = model.Title.Trim().ToLower().Replace(" ", "-");
            }

            ModelState.Remove("Alias");

            if (ModelState.IsValid)
            {
                try
                {
                    model.CreateDate = DateTime.Now;
                    model.ModifierDate = DateTime.Now;
                    model.CreateBy = "Admin";
                    model.IsActive = true;

                    _dbconnect.TbNews.Add(model);
                    await _dbconnect.SaveChangesAsync();

                    TempData["Success"] = "Thêm tin tức thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi lưu: {ex.Message}");
                }
            }

            ViewBag.CategoryList = new SelectList(_dbconnect.TbCategories.ToList(), "Id", "Title", model.CategoryId);
            return View(model);
        }

        // ========== EDIT ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _dbconnect.TbNews.Find(id);
            if (item == null)
            {
                TempData["Error"] = "Không tìm thấy tin tức!";
                return RedirectToAction("Index");
            }

            ViewBag.CategoryList = new SelectList(_dbconnect.TbCategories.ToList(), "Id", "Title", item.CategoryId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TbNews model)
        {
            if (!string.IsNullOrEmpty(model.Title))
            {
                model.Alias = model.Title.Trim().ToLower().Replace(" ", "-");
            }

            ModelState.Remove("Alias");

            if (ModelState.IsValid)
            {
                try
                {
                    var item = _dbconnect.TbNews.Find(model.Id);
                    if (item == null)
                    {
                        TempData["Error"] = "Không tìm thấy tin tức!";
                        return RedirectToAction("Index");
                    }

                    item.Title = model.Title;
                    item.Alias = model.Alias;
                    item.CategoryId = model.CategoryId;
                    item.Description = model.Description;
                    item.Detail = model.Detail;
                    item.Image = model.Image;
                    item.SeoTitle = model.SeoTitle;
                    item.SeoDescription = model.SeoDescription;
                    item.SeoKeyword = model.SeoKeyword;
                    item.IsActive = model.IsActive;
                    item.ModifierDate = DateTime.Now;
                    item.ModifierBy = "Admin";

                    _dbconnect.Update(item);
                    await _dbconnect.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật tin tức thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi cập nhật: {ex.Message}");
                }
            }

            ViewBag.CategoryList = new SelectList(_dbconnect.TbCategories.ToList(), "Id", "Title", model.CategoryId);
            return View(model);
        }

        // ========== TOGGLE ACTIVE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var item = _dbconnect.TbNews.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy tin tức!" });
                }

                item.IsActive = !item.IsActive;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                string status = item.IsActive ? "hiển thị" : "ẩn";
                return Json(new
                {
                    success = true,
                    isActive = item.IsActive,
                    message = $"Đã chuyển tin tức sang trạng thái {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== DELETE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = _dbconnect.TbNews.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy tin tức!" });
                }

                _dbconnect.TbNews.Remove(item);
                await _dbconnect.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa tin tức thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== DELETE ALL ==========
        [HttpPost]
        public IActionResult DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',');
                if (items.Any())
                {
                    foreach (var item in items)
                    {
                        if (int.TryParse(item, out int id))
                        {
                            var obj = _dbconnect.TbNews.Find(id);
                            if (obj != null)
                            {
                                _dbconnect.TbNews.Remove(obj);
                            }
                        }
                    }

                    _dbconnect.SaveChanges();
                    return Json(new { success = true, message = "Đã xóa thành công các bản ghi đã chọn." });
                }
            }

            return Json(new { success = false, message = "Không có bản ghi nào được chọn để xóa." });
        }
    }
}
