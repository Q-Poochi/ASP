using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using System.Linq;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class DetailController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DetailController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Detail/Index/ao-len-nam-83
        public IActionResult Index(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Tách productId từ slug (format: ao-len-nam-83)
            var parts = id.Split('-');
            if (parts.Length == 0 || !int.TryParse(parts[^1], out int productId))
            {
                return NotFound();
            }

            var product = _db.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Size)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Color)
                .Include(x => x.TbProductImages)
                .FirstOrDefault(x => x.Id == productId && x.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            // Lấy danh sách Size và Color có sẵn cho sản phẩm này
            ViewBag.AvailableSizes = product.TbDetailProducts
                .Where(x => x.Size != null)
                .Select(x => x.Size)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            ViewBag.AvailableColors = product.TbDetailProducts
                .Where(x => x.Color != null)
                .Select(x => x.Color)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            return View(product);
        }

        // GET: /Detail/GetVariantDetails
        // AJAX endpoint được gọi từ JavaScript
        [HttpGet]
        public IActionResult GetVariantDetails(int productId, int sizeId, int colorId)
        {
            var variant = _db.TbDetailProducts
                .FirstOrDefault(d => d.ProductID == productId
                                  && d.SizeID == sizeId
                                  && d.ColorID == colorId);

            if (variant == null || variant.Quantity <= 0)
            {
                return Json(new { success = false, message = "Out of Stock" });
            }

            decimal originalPrice = variant.PriceAdjustment.GetValueOrDefault();
            decimal finalPrice = variant.FinalPrice;
            bool isSale = variant.IsOnSale && (finalPrice < originalPrice);

            return Json(new
            {
                success = true,
                variantId = variant.Id,
                quantity = variant.Quantity,
                finalPrice = finalPrice,
                originalPrice = originalPrice,
                isSale = isSale
            });
        }
    }
}