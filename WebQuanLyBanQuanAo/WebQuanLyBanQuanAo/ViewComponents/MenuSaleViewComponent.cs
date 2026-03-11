using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using WebQuanLyBanQuanAo.ViewModel;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuSale : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public MenuSale(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Hiển thị sản phẩm giảm giá
        /// </summary>
        /// <param name="count">Số lượng sản phẩm hiển thị</param>
        /// <param name="featuredOnly">Chỉ hiển thị sản phẩm nổi bật</param>
        public async Task<IViewComponentResult> InvokeAsync(int? count = null, bool featuredOnly = false)
        {
            var now = DateTime.Now;

            // Lấy danh mục sản phẩm đang active
            var categories = await _context.TbProductCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Position)
                .ToListAsync();

            // Query sản phẩm có giảm giá
            var query = _context.TbProducts
                .Where(x => x.IsActive)
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Color)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Size)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.ProductImages)
                .Where(p => p.TbDetailProducts.Any(dp =>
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
                ));

            // Nếu chỉ lấy sản phẩm nổi bật
            if (featuredOnly)
            {
                query = query.Where(x => x.IsFeature);
            }

            query = query.OrderByDescending(x => x.IsFeature)
                         .ThenByDescending(x => x.CreateDate);

            // Lấy data về client
            var products = count.HasValue
                ? await query.Take(count.Value).ToListAsync()
                : await query.ToListAsync();

            // Xử lý dữ liệu
            var productItems = new List<ProductItemViewModel>();

            foreach (var p in products)
            {
                var item = new ProductItemViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Alias = p.Alias,
                    Image = p.Image,
                    Price = p.Price,
                    PriceSale = p.PriceSale,
                    IsSale = p.IsSale,
                    IsNew = p.IsNew,
                    IsFeature = p.IsFeature,
                    IsHome = p.IsHome,
                    CreateDate = p.CreateDate,
                    CategoryAlias = p.CategoryProduct?.Alias ?? "",
                    CategoryName = p.CategoryProduct?.Title ?? ""
                };

                // Tính toán giá từ biến thể
                if (p.TbDetailProducts != null && p.TbDetailProducts.Any())
                {
                    var finalPrices = new List<decimal>();
                    var originalPrices = new List<decimal>();
                    var hasAnySale = false;
                    var maxDiscount = 0;

                    foreach (var detail in p.TbDetailProducts)
                    {
                        var isOnSale = IsOnSale(detail, now);
                        var finalPrice = GetFinalPrice(detail, now);
                        var originalPrice = detail.PriceAdjustment ?? p.Price;

                        finalPrices.Add(finalPrice);
                        originalPrices.Add(originalPrice);

                        if (isOnSale)
                        {
                            hasAnySale = true;
                            if (detail.DiscountPercent.HasValue && detail.DiscountPercent.Value > maxDiscount)
                            {
                                maxDiscount = detail.DiscountPercent.Value;
                            }
                        }
                    }

                    item.MinPrice = finalPrices.Min();
                    item.MaxPrice = finalPrices.Max();
                    item.OriginalPrice = originalPrices.Min();
                    item.HasActiveSale = hasAnySale;
                    item.MaxDiscountPercent = maxDiscount;
                    item.TotalQuantity = p.TbDetailProducts.Sum(d => d.Quantity);
                }
                else
                {
                    item.MinPrice = p.Price;
                    item.MaxPrice = p.Price;
                    item.OriginalPrice = p.Price;
                    item.HasActiveSale = false;
                    item.MaxDiscountPercent = 0;
                    item.TotalQuantity = 0;
                }

                // Lấy ảnh chính
                item.MainImage = GetMainImage(p);

                productItems.Add(item);
            }

            var viewModel = new MenuArrivalsViewModel
            {
                Categories = categories,
                Products = productItems
            };

            return View(viewModel);
        }

        // Helper: Kiểm tra sale
        private bool IsOnSale(TbDetailProduct detail, DateTime now)
        {
            if (!detail.SalePrice.HasValue || detail.SalePrice >= detail.PriceAdjustment)
                return false;

            if (detail.SaleStartDate.HasValue && detail.SaleEndDate.HasValue)
            {
                return now >= detail.SaleStartDate && now <= detail.SaleEndDate;
            }

            if (detail.SaleStartDate.HasValue)
            {
                return now >= detail.SaleStartDate;
            }

            if (detail.SaleEndDate.HasValue)
            {
                return now <= detail.SaleEndDate;
            }

            return true;
        }

        // Helper: Tính giá cuối cùng
        private decimal GetFinalPrice(TbDetailProduct detail, DateTime now)
        {
            if (IsOnSale(detail, now) && detail.SalePrice.HasValue)
            {
                return detail.SalePrice.Value;
            }
            return detail.PriceAdjustment ?? 0;
        }

            
        // Helper: Lấy ảnh chính
        private string GetMainImage(TbProduct product)
        {
            if (product.TbDetailProducts == null || !product.TbDetailProducts.Any())
                return product.Image;

            var detailImages = product.TbDetailProducts
                .SelectMany(d => d.ProductImages ?? new List<TbProductImage>())
                .Where(img => img != null && !string.IsNullOrEmpty(img.Image))
                .OrderBy(img => img.IsDefault ? 0 : 1)
                .ThenBy(img => img.SortOrder)
                .FirstOrDefault();

            if (detailImages != null)
                return detailImages.Image;

            return product.Image;
        }
    }
}