using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using System.Linq;
using WebQuanLyBanQuanAo.Models.EF; // Đảm bảo có dòng này để gọi TbQuangCao

namespace WebQuanLyBanQuanAo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // --- 1. LẤY DANH SÁCH BANNER (MỚI THÊM) ---
            // Lấy banner loại 1 (Slide chính) và đang Bật (IsActive = true)
            var banners = _context.TbQuangCaos
                            .Where(x => x.Type == 1 && x.IsActive)
                            .OrderByDescending(x => x.CreateDate)
                            .ToList();

            // --- 2. LẤY SẢN PHẨM (CODE CŨ GIỮ NGUYÊN) ---
            // Lấy sản phẩm mới nhất
            var newProducts = _context.TbProducts
                .Where(p => p.IsActive)
                .Include(p => p.TbDetailProducts).ThenInclude(d => d.Size)
                .Include(p => p.TbDetailProducts).ThenInclude(d => d.Color)
                .Include(p => p.CategoryProduct)
                .OrderByDescending(p => p.CreateDate)
                .Take(12)
                .ToList();

            // Lấy sản phẩm bán chạy
            var bestSellers = _context.TbProducts
                .Where(p => p.IsActive && p.IsFeature)
                .Include(p => p.TbDetailProducts)
                .Include(p => p.CategoryProduct)
                .Take(10)
                .ToList();

            // Đưa sản phẩm vào ViewBag (như cũ)
            ViewBag.NewProducts = newProducts;
            ViewBag.BestSellers = bestSellers;

            // --- 3. TRẢ VỀ VIEW KÈM DATA BANNER ---
            // Lưu ý: Mình truyền biến 'banners' vào đây để bên View dùng @model
            return View(banners);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult FAQ()
        {
            return View();
        }
    }
}