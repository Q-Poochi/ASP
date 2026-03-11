using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    public class QuangCaoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public QuangCaoController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. Danh sách Quảng cáo
        public async Task<IActionResult> Index()
        {
            var items = await _context.TbQuangCaos.OrderByDescending(x => x.Id).ToListAsync();
            return View(items);
        }

        // 2. Thêm mới - GET
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // 3. Thêm mới - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TbQuangCao model, IFormFile? AnhDaiDien)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh
                if (AnhDaiDien != null && AnhDaiDien.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhDaiDien.FileName);
                    var uploadPath = Path.Combine(_env.WebRootPath, "images", "banners");

                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await AnhDaiDien.CopyToAsync(stream);
                    }

                    // Lưu đường dẫn vào DB
                    model.Image = "/images/banners/" + fileName;
                }

                // Gán thông tin tạo
                model.CreateDate = DateTime.Now;
                model.ModifierDate = DateTime.Now;

                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // 4. Sửa - GET
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.TbQuangCaos.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

       
        // 5. Sửa - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbQuangCao model, IFormFile? AnhDaiDien)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingItem = await _context.TbQuangCaos.FindAsync(id);
                    if (existingItem == null) return NotFound();

                    // Cập nhật thông tin cơ bản
                    existingItem.Title = model.Title;
                    existingItem.Decription = model.Decription;
                    existingItem.Link = model.Link;
                    existingItem.Type = model.Type;
                    existingItem.ModifierDate = DateTime.Now;

                    // Xử lý upload ảnh mới (nếu có)
                    if (AnhDaiDien != null && AnhDaiDien.Length > 0)
                    {
                        var extension = Path.GetExtension(AnhDaiDien.FileName);
                        var fileName = Guid.NewGuid().ToString() + extension;

                        // Đường dẫn thư mục lưu ảnh
                        var uploadPath = Path.Combine(_env.WebRootPath, "images", "banners");

                        // 👉 THÊM DÒNG NÀY ĐỂ TẠO THƯ MỤC NẾU CHƯA CÓ
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        var filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await AnhDaiDien.CopyToAsync(stream);
                        }

                        // Cập nhật đường dẫn ảnh mới vào DB
                        existingItem.Image = "/images/banners/" + fileName;
                    }

                    _context.Update(existingItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbQuangCaos.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TbQuangCaos.FindAsync(id);
            if (item != null)
            {
                // Xóa luôn ảnh trong thư mục để đỡ rác bộ nhớ
                if (!string.IsNullOrEmpty(item.Image))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, item.Image.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath)) System.IO.File.Delete(imagePath);
                }

                _context.TbQuangCaos.Remove(item);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // CODE DÀNH CHO NÚT ẨN/HIỆN (HIỂN THỊ)
        [HttpPost]
        public async Task<IActionResult> IsActive(int id)
        {
            var item = await _context.TbQuangCaos.FindAsync(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive; // Đảo ngược trạng thái
                await _context.SaveChangesAsync();
                return Json(new { success = true, isActive = item.IsActive });
            }
            return Json(new { success = false });
        }
    }
}