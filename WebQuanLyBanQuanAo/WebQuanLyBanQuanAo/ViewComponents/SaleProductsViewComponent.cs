using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class SaleProductsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SaleProductsViewComponent> _logger;

        public SaleProductsViewComponent(
            ApplicationDbContext context,
            ILogger<SaleProductsViewComponent> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                _logger.LogInformation("[SaleProducts] Starting...");

                var now = DateTime.Now;

                var products = await _context.TbProducts
                    .Include(p => p.TbProductImages)
                    .Include(p => p.TbDetailProducts)
                        .ThenInclude(dp => dp.Size)
                    .Include(p => p.TbDetailProducts)
                        .ThenInclude(dp => dp.Color)
                    .Include(p => p.TbDetailProducts)
                        .ThenInclude(dp => dp.ProductImages)
                    .Where(p => p.IsActive &&
                           p.TbDetailProducts.Any(dp =>
                               dp.SalePrice.HasValue &&
                               dp.PriceAdjustment.HasValue &&
                               dp.SalePrice < dp.PriceAdjustment &&
                               dp.Quantity > 0 &&
                               (
                                   (dp.SaleStartDate.HasValue && dp.SaleEndDate.HasValue &&
                                    now >= dp.SaleStartDate && now <= dp.SaleEndDate) ||
                                   (dp.SaleStartDate.HasValue && !dp.SaleEndDate.HasValue &&
                                    now >= dp.SaleStartDate) ||
                                   (!dp.SaleStartDate.HasValue && dp.SaleEndDate.HasValue &&
                                    now <= dp.SaleEndDate) ||
                                   (!dp.SaleStartDate.HasValue && !dp.SaleEndDate.HasValue)
                               )
                           ))
                    .OrderByDescending(p => p.CreateDate)
                    .Take(12)
                    .ToListAsync();

                _logger.LogInformation($"[SaleProducts] Found {products.Count} products");

                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[SaleProducts] Error: {ex.Message}");
                return View(new List<TbProduct>());
            }
        }
    }
}