using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using System;
using System.Linq;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class NewsletterController : Controller
    {
        private readonly ApplicationDbContext _db;

        public NewsletterController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult Subscribe(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Json(new { success = false, message = "Email không được để trống!" });
                }

                // Kiểm tra email đã tồn tại chưa
                var existingSubscriber = _db.TbSubcribes
                    .FirstOrDefault(s => s.Email.ToLower() == email.ToLower());

                if (existingSubscriber != null)
                {
                    return Json(new { success = false, message = "Email này đã đăng ký rồi!" });
                }

                // Thêm subscriber mới
                var newSubscriber = new TbSubcribe
                {
                    Email = email,
                    CreateDate = DateTime.Now
                };

                _db.TbSubcribes.Add(newSubscriber);
                _db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Đăng ký thành công! Kiểm tra email để nhận mã giảm giá 20%."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra. Vui lòng thử lại sau!"
                });
            }
        }
    }
}