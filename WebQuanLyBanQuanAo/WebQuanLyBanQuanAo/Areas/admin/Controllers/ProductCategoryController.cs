using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Differencing;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

[Area("admin")]
[Route("admin/[controller]")]
public class ProductCategoryController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ProductCategoryController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // ========== INDEX ==========
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        var items = _db.TbProductCategories
            .OrderByDescending(x => x.Id)
            .ToList();

        return View(items);
    }

    // ========== ADD GET ==========
    [HttpGet("add")]
    public IActionResult Add()
    {
        var model = new TbProductCategory
        {
            IsActive = true,
            CreateDate = DateTime.Now
        };

        return View(model);
    }

    // ========== ADD POST ==========
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(TbProductCategory model, IFormFile? ImageFile)
    {
        try
        {
            ModelState.Remove("TbProducts");
            ModelState.Remove("ImageFile");

            if (ModelState.IsValid)
            {
                // Xử lý upload hình ảnh
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    model.Image = await SaveImage(ImageFile);
                }

                if (!string.IsNullOrEmpty(model.Title))
                {
                    model.Alias = GenerateAlias(model.Title);
                }

                if (string.IsNullOrEmpty(model.SeoTitle))
                {
                    model.SeoTitle = model.Title;
                }

                model.CreateDate = DateTime.Now;
                model.CreateBy = User.Identity?.Name ?? "Admin";

                _db.TbProductCategories.Add(model);
                _db.SaveChanges();

                TempData["Success"] = "Thêm danh mục sản phẩm thành công!";
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
        }

        return View(model);
    }

    // ========== EDIT GET ==========
    [HttpGet("edit/{id}")]
    public IActionResult Edit(int id)
    {
        var item = _db.TbProductCategories.Find(id);

        if (item == null)
        {
            TempData["Error"] = "Không tìm thấy danh mục!";
            return RedirectToAction("Index");
        }

        return View(item);
    }

    // ========== EDIT POST ==========
    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TbProductCategory model, IFormFile? ImageFile)
    {
        try
        {
            ModelState.Remove("TbProducts");
            ModelState.Remove("ImageFile");

            if (ModelState.IsValid)
            {
                var item = _db.TbProductCategories.Find(id);

                if (item == null)
                {
                    TempData["Error"] = "Không tìm thấy danh mục!";
                    return RedirectToAction("Index");
                }

                // Xử lý upload hình ảnh mới
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Xóa ảnh cũ nếu có
                    if (!string.IsNullOrEmpty(item.Image))
                    {
                        DeleteImage(item.Image);
                    }
                    item.Image = await SaveImage(ImageFile);
                }

                item.Title = model.Title;
                item.Alias = !string.IsNullOrEmpty(model.Alias) ? model.Alias : GenerateAlias(model.Title);
                item.Description = model.Description;
                item.Icon = model.Icon;
                item.SeoTitle = model.SeoTitle;
                item.SeoDescription = model.SeoDescription;
                item.SeoKeyword = model.SeoKeyword;
                item.IsActive = model.IsActive;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = User.Identity?.Name ?? "Admin";

                _db.SaveChanges();

                TempData["Success"] = "Cập nhật danh mục thành công!";
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
        }

        return View(model);
    }

    // ========== DELETE ==========
    [HttpPost("delete")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            var item = _db.TbProductCategories.Find(id);

            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy danh mục!" });
            }

            var hasProducts = _db.TbProducts.Any(p => p.CategoryProductId == id);
            if (hasProducts)
            {
                return Json(new { success = false, message = "Không thể xóa danh mục đang có sản phẩm!" });
            }

            // Xóa hình ảnh nếu có
            if (!string.IsNullOrEmpty(item.Image))
            {
                DeleteImage(item.Image);
            }

            _db.TbProductCategories.Remove(item);
            _db.SaveChanges();

            return Json(new { success = true, message = "Xóa danh mục thành công!" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Delete error: {ex.Message}");
            return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
        }
    }

    // ========== DELETE IMAGE ==========
    [HttpPost("deleteimage")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteImage(int id)
    {
        try
        {
            var item = _db.TbProductCategories.Find(id);

            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy danh mục!" });
            }

            if (string.IsNullOrEmpty(item.Image))
            {
                return Json(new { success = false, message = "Danh mục chưa có hình ảnh!" });
            }

            // Xóa file
            DeleteImage(item.Image);

            // Cập nhật database
            item.Image = null;
            item.ModifierDate = DateTime.Now;
            item.ModifierBy = User.Identity?.Name ?? "Admin";
            _db.SaveChanges();

            return Json(new { success = true, message = "Xóa hình ảnh thành công!" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DeleteImage error: {ex.Message}");
            return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
        }
    }

    // ========== TOGGLE ACTIVE ==========
    [HttpPost("toggleactive")]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleActive(int id)
    {
        try
        {
            var item = _db.TbProductCategories.Find(id);

            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy danh mục!" });
            }

            item.IsActive = !item.IsActive;
            item.ModifierDate = DateTime.Now;
            item.ModifierBy = User.Identity?.Name ?? "Admin";

            _db.SaveChanges();

            return Json(new
            {
                success = true,
                message = item.IsActive ? "Đã bật hiển thị danh mục!" : "Đã ẩn danh mục!",
                isActive = item.IsActive
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ToggleActive error: {ex.Message}");
            return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
        }
    }

    // ========== HELPER METHODS ==========

    // Lưu hình ảnh
    private async Task<string> SaveImage(IFormFile file)
    {
        // Tạo tên file unique
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        // Đường dẫn lưu: wwwroot/Uploads/Categories
        var uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "Categories");

        // Tạo thư mục nếu chưa có
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var filePath = Path.Combine(uploadsFolder, fileName);

        // Lưu file
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        // Trả về đường dẫn tương đối
        return $"/Uploads/Categories/{fileName}";
    }

    // Xóa hình ảnh
    private void DeleteImage(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;

        try
        {
            var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting image: {ex.Message}");
        }
    }

    // Generate Alias
    private string GenerateAlias(string title)
    {
        if (string.IsNullOrEmpty(title)) return string.Empty;

        string alias = title.ToLower();

        alias = alias.Replace("á", "a").Replace("à", "a").Replace("ả", "a").Replace("ã", "a").Replace("ạ", "a");
        alias = alias.Replace("â", "a").Replace("ấ", "a").Replace("ầ", "a").Replace("ẩ", "a").Replace("ẫ", "a").Replace("ậ", "a");
        alias = alias.Replace("ă", "a").Replace("ắ", "a").Replace("ằ", "a").Replace("ẳ", "a").Replace("ẵ", "a").Replace("ặ", "a");
        alias = alias.Replace("é", "e").Replace("è", "e").Replace("ẻ", "e").Replace("ẽ", "e").Replace("ẹ", "e");
        alias = alias.Replace("ê", "e").Replace("ế", "e").Replace("ề", "e").Replace("ể", "e").Replace("ễ", "e").Replace("ệ", "e");
        alias = alias.Replace("í", "i").Replace("ì", "i").Replace("ỉ", "i").Replace("ĩ", "i").Replace("ị", "i");
        alias = alias.Replace("ó", "o").Replace("ò", "o").Replace("ỏ", "o").Replace("õ", "o").Replace("ọ", "o");
        alias = alias.Replace("ô", "o").Replace("ố", "o").Replace("ồ", "o").Replace("ổ", "o").Replace("ỗ", "o").Replace("ộ", "o");
        alias = alias.Replace("ơ", "o").Replace("ớ", "o").Replace("ờ", "o").Replace("ở", "o").Replace("ỡ", "o").Replace("ợ", "o");
        alias = alias.Replace("ú", "u").Replace("ù", "u").Replace("ủ", "u").Replace("ũ", "u").Replace("ụ", "u");
        alias = alias.Replace("ư", "u").Replace("ứ", "u").Replace("ừ", "u").Replace("ử", "u").Replace("ữ", "u").Replace("ự", "u");
        alias = alias.Replace("ý", "y").Replace("ỳ", "y").Replace("ỷ", "y").Replace("ỹ", "y").Replace("ỵ", "y");
        alias = alias.Replace("đ", "d");

        alias = System.Text.RegularExpressions.Regex.Replace(alias, @"[^a-z0-9\s-]", "");
        alias = System.Text.RegularExpressions.Regex.Replace(alias, @"\s+", "-");
        alias = System.Text.RegularExpressions.Regex.Replace(alias, @"-+", "-");
        alias = alias.Trim('-');

        return alias;
    }
}