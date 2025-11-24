using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using System;
using System.Linq;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;
        public CategoryController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }


        public IActionResult Index()
        {
            {
                var items = _dbconnect.TbCategories.ToList();
                return View(items);
            }
        }

        public IActionResult Details(int id)
        {
            var category = _dbconnect.TbCategories.Find(id);
            if (category == null)
                return NotFound();

            var news = _dbconnect.TbNews.Where(n => n.CategoryId == id)
                                        .OrderByDescending(n => n.CreateDate)
                                        .ToList();

            ViewBag.CategoryName = category.Title;
            return View(news);
        }

        // ========== CREATE ==========
        [HttpGet]
        public IActionResult Add()
        {
            return View(new TbCategory
            {
                Position = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(TbCategory model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.ModifierDate = DateTime.Now;
                model.Alias = Models.Common.Filter.FilterChar(model.Title);

                _dbconnect.TbCategories.Add(model);
                _dbconnect.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========== UPDATE ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _dbconnect.TbCategories.Find(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TbCategory model)
        {
            if (ModelState.IsValid)
            {
                var item = _dbconnect.TbCategories.Find(model.Id);
                if (item == null)
                    return NotFound();

                item.Title = model.Title;
                item.Description = model.Description;
                item.Alias = Models.Common.Filter.FilterChar(model.Title);
                item.SeoTitle = model.SeoTitle;
                item.SeoDecription = model.SeoDecription;
                item.SeoKeyword = model.SeoKeyword;
                item.Position = model.Position;
                item.ModifierBy = model.ModifierBy;
                item.ModifierDate = DateTime.Now;

                _dbconnect.Update(item);
                _dbconnect.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ========== DELETE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var item = _dbconnect.TbCategories.Find(id);
            if (item == null)
                return Json(new { success = false });

            // Xóa toàn bộ tin tức liên quan đến Category
            var relatedNews = _dbconnect.TbNews.Where(n => n.CategoryId == id).ToList();
            if (relatedNews.Any())
            {
                _dbconnect.TbNews.RemoveRange(relatedNews);
            }

            _dbconnect.TbCategories.Remove(item);
            _dbconnect.SaveChanges();

            return Json(new { success = true });
        }
        // ========== TOGGLE ACTIVE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var item = _dbconnect.TbCategories.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy danh mục!" });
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
                    message = $"Đã chuyển danh mục sang trạng thái {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

    }
}

