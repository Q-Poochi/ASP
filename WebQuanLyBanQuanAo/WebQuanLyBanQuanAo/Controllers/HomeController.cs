using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using System.Linq;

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
            // Lấy sản phẩm mới nhất
            var newProducts = _context.TbProducts
                .Where(p => p.IsActive)
                .Include(p => p.TbDetailProducts)
                    .ThenInclude(d => d.Size)
                .Include(p => p.TbDetailProducts)
                    .ThenInclude(d => d.Color)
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

            ViewBag.NewProducts = newProducts;
            ViewBag.BestSellers = bestSellers;

            return View();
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