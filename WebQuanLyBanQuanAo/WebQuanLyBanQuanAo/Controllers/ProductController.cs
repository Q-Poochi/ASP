using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Data;
using X.PagedList;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ProductController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Product hoặc /Product/Index
        public IActionResult Index(int? page, int? categoryId, decimal? minPrice, decimal? maxPrice, string? size, string? color)
        {
            int pageSize = 12;
            int pageNumber = page ?? 1;

            var query = _db.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Size)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Color)
                .Where(x => x.IsActive);

            if (!string.IsNullOrEmpty(size))
            {
                query = query.Where(x => x.TbDetailProducts.Any(d => d.Size != null && d.Size.SizeName == size));
            }
            if (!string.IsNullOrEmpty(color))
            {
                query = query.Where(x => x.TbDetailProducts.Any(d => d.Color != null && d.Color.ColorName == color));
            }

            var products = query
                .OrderByDescending(x => x.CreateDate)
                .ToPagedList(pageNumber, pageSize);

            ViewBag.AvailableSizes = _db.TbDetailProducts
                .Where(x => x.SizeID.HasValue)
                .Select(x => x.Size)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            ViewBag.AvailableColors = _db.TbDetailProducts
                .Where(x => x.ColorID.HasValue)
                .Select(x => x.Color)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            var wishlistIds = new List<int>();
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                wishlistIds = _db.TbUserWishlists
                    .Where(x => x.UserID == userId)
                    .Select(x => x.ProductID)
                    .ToList();
            }

            // Truyền danh sách ID này sang View
            ViewBag.WishlistIds = wishlistIds;

            return View(products);
        }

        // GET: /Product/Detail/ten-san-pham-83
        [Route("Product/Detail/{slug}")]
        public IActionResult Detail(string slug)
        {
            // Tách id từ slug (format: ten-san-pham-5)
            var parts = slug.Split('-');
            if (parts.Length == 0 || !int.TryParse(parts[^1], out int id))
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
                .FirstOrDefault(x => x.Id == id && x.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            // Lấy danh sách Size và Color có sẵn cho sản phẩm này
            ViewBag.AvailableSizes = product.TbDetailProducts
                .Where(x => x.Size != null && x.Quantity > 0)
                .Select(x => x.Size)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            ViewBag.AvailableColors = product.TbDetailProducts
                .Where(x => x.Color != null && x.Quantity > 0)
                .Select(x => x.Color)
                .Distinct()
                .OrderBy(x => x.SortOrder)
                .ToList();

            return RedirectToAction("Index", "Detail", new { id = slug });
        }

        // GET: /Product/GetVariantDetails
        [HttpGet]
        public async Task<IActionResult> GetVariantDetails(int productId, int sizeId, int colorId)
        {
            try
            {
                var now = DateTime.Now;

                var variant = await _db.TbDetailProducts
                    .Include(d => d.Product)
                    .FirstOrDefaultAsync(d =>
                        d.ProductID == productId &&
                        d.SizeID == sizeId &&
                        d.ColorID == colorId);

                if (variant == null)
                {
                    return Json(new { success = false, message = "Variant not found" });
                }

                if (variant.Quantity <= 0)
                {
                    return Json(new { success = false, message = "Out of stock" });
                }

                // Tính giá
                decimal finalPrice;
                decimal originalPrice = variant.PriceAdjustment ?? variant.Product.Price;
                bool isSale = false;

                // Kiểm tra sale
                if (variant.SalePrice.HasValue && variant.SalePrice < originalPrice)
                {
                    bool isActiveSale = true;

                    if (variant.SaleStartDate.HasValue && now < variant.SaleStartDate)
                        isActiveSale = false;

                    if (variant.SaleEndDate.HasValue && now > variant.SaleEndDate)
                        isActiveSale = false;

                    if (isActiveSale)
                    {
                        finalPrice = variant.SalePrice.Value;
                        isSale = true;
                    }
                    else
                    {
                        finalPrice = originalPrice;
                    }
                }
                else
                {
                    finalPrice = originalPrice;
                }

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
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Replace your existing FindProduct method with this:
        [HttpGet]
        public IActionResult FindProduct(string keyword)
        {
            if (string.IsNullOrEmpty(keyword) || keyword.Length < 2)
            {
                return Json(new { success = false });
            }

            // We need to include TbDetailProducts to calculate price dynamically
            var products = _db.TbProducts
                .AsNoTracking()
                .Include(x => x.TbDetailProducts) // Load variants
                .Where(x => x.Title.Contains(keyword) || x.CategoryProduct.Title.Contains(keyword))
                .Take(10)
                .ToList() // Execute query first to do complex logic in memory
                .Select(x => new
                {
                    id = x.Id,
                    alias = x.Alias,
                    title = x.Title,
                    image = x.Image,
                    // Use the calculated property we added to TbProduct model
                    price =  x.Price,
                    priceSale = x.PriceSale
                })
                .ToList();

            return Json(new { success = true, data = products });
        }

        // 2. Trang kết quả tìm kiếm (Khi nhấn Enter)
        public IActionResult Search(string keyword, int? page)
        {
            var items = _db.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts) // 👈 QUAN TRỌNG: Phải có dòng này mới lấy được giá biến thể
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                items = items.Where(x => x.Title.Contains(keyword) || x.CategoryProduct.Title.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            int pageSize = 12;
            int pageNumber = (page ?? 1);

            // Trả về View Index để hiển thị
            return View("Index", items.ToPagedList(pageNumber, pageSize));
        }
    }
}