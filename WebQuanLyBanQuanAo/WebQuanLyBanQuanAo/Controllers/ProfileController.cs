using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace WebQuanLyBanQuanAo.Controllers
{
    [Authorize] // Bắt buộc đăng nhập
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Profile/Index
        public async Task<IActionResult> Index()
        {
            // Lấy ID User hiện tại
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Tìm user trong DB
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            // Map dữ liệu sang ViewModel
            var model = new UserProfileViewModel
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName ?? "", // Nếu null thì để trống
                PhoneNumber = user.PhoneNumber,
                // Address = user.Address // Mở comment nếu bạn đã có cột Address trong User
            };

            return View(model);
        }

        // POST: /Profile/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(userId);

            if (user == null) return NotFound();

            // Cập nhật thông tin
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            // user.Address = model.Address; // Mở comment nếu có cột Address

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật hồ sơ thành công!";
            return RedirectToAction("Index");
        }
    }
}