using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuSaleViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public MenuSaleViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        // ========================================
        // CHỌN 1 TRONG 3 PHIÊN BẢN
        // ========================================

        // ✅ PHIÊN BẢN 1: Sản phẩm đang Sale (IsSale = true)
        // Hiển thị các sản phẩm được đánh dấu là đang sale
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var saleProducts = await _context.TbProducts
                    .Where(x => x.IsSale && x.IsActive)
                    .Include(x => x.CategoryProduct)
                    .Include(x => x.TbDetailProducts)
                    .Include(x => x.TbProductImages)
                    .OrderByDescending(x => x.CreateDate)
                    .Take(10) // Lấy 10 sản phẩm mới nhất
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"✅ MenuSale: Loaded {saleProducts.Count} sale products");

                return View(saleProducts);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MenuSale Error: {ex.Message}");
                return View(new System.Collections.Generic.List<WebQuanLyBanQuanAo.Models.EF.TbProduct>());
            }
        }

        /*
        // ✅ PHIÊN BẢN 2: Sản phẩm bán chạy (Theo số lượng đơn hàng)
        // Hiển thị sản phẩm có nhiều đơn hàng nhất
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var bestSellerProducts = await _context.TbProducts
                    .Where(x => x.IsActive)
                    .Include(x => x.CategoryProduct)
                    .Include(x => x.TbDetailProducts)
                    .Include(x => x.TbProductImages)
                    .Include(x => x.TbOrderDetails)
                    .OrderByDescending(x => x.TbOrderDetails.Sum(o => o.Quantity))
                    .Take(10)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"✅ MenuSale: Loaded {bestSellerProducts.Count} best seller products");

                return View(bestSellerProducts);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MenuSale Error: {ex.Message}");
                return View(new System.Collections.Generic.List<WebQuanLyBanQuanAo.Models.EF.TbProduct>());
            }
        }
        */

        /*
        // ✅ PHIÊN BẢN 3: Sản phẩm nổi bật (IsFeature = true)
        // Hiển thị sản phẩm được đánh dấu nổi bật
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var featuredProducts = await _context.TbProducts
                    .Where(x => x.IsFeature && x.IsActive)
                    .Include(x => x.CategoryProduct)
                    .Include(x => x.TbDetailProducts)
                    .Include(x => x.TbProductImages)
                    .OrderByDescending(x => x.CreateDate)
                    .Take(10)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"✅ MenuSale: Loaded {featuredProducts.Count} featured products");

                return View(featuredProducts);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MenuSale Error: {ex.Message}");
                return View(new System.Collections.Generic.List<WebQuanLyBanQuanAo.Models.EF.TbProduct>());
            }
        }
        */

        /*
        // ✅ PHIÊN BẢN 4: Sản phẩm có giảm giá (PriceSale < Price)
        // Hiển thị sản phẩm thực sự có giảm giá
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var discountProducts = await _context.TbProducts
                    .Where(x => x.IsActive && x.PriceSale.HasValue && x.PriceSale < x.Price)
                    .Include(x => x.CategoryProduct)
                    .Include(x => x.TbDetailProducts)
                    .Include(x => x.TbProductImages)
                    .OrderByDescending(x => (x.Price - x.PriceSale.Value)) // Giảm nhiều nhất
                    .Take(10)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"✅ MenuSale: Loaded {discountProducts.Count} discount products");

                return View(discountProducts);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MenuSale Error: {ex.Message}");
                return View(new System.Collections.Generic.List<WebQuanLyBanQuanAo.Models.EF.TbProduct>());
            }
        }
        */

        /*
        // ✅ PHIÊN BẢN 5: Kết hợp (Sale + Feature + Bán chạy)
        // Hiển thị sản phẩm theo nhiều tiêu chí
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var products = await _context.TbProducts
                    .Where(x => x.IsActive && (x.IsSale || x.IsFeature))
                    .Include(x => x.CategoryProduct)
                    .Include(x => x.TbDetailProducts)
                    .Include(x => x.TbProductImages)
                    .Include(x => x.TbOrderDetails)
                    .OrderByDescending(x => x.IsFeature) // Nổi bật trước
                    .ThenByDescending(x => x.IsSale) // Sale tiếp theo
                    .ThenByDescending(x => x.TbOrderDetails.Sum(o => o.Quantity)) // Bán chạy
                    .Take(10)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"✅ MenuSale: Loaded {products.Count} mixed products");

                return View(products);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ MenuSale Error: {ex.Message}");
                return View(new System.Collections.Generic.List<WebQuanLyBanQuanAo.Models.EF.TbProduct>());
            }
        }
        */
    }
}

// ========================================
// HƯỚNG DẪN SỬ DỤNG:
// ========================================
// 
// 1. PHIÊN BẢN 1 (Mặc định): Sản phẩm đang sale
//    - Lấy từ TbProduct.IsSale = true
//    - Phù hợp: Website thường xuyên có chương trình sale
//
// 2. PHIÊN BẢN 2: Sản phẩm bán chạy thực tế
//    - Dựa vào số lượng bán từ TbOrderDetails
//    - Phù hợp: Website muốn hiển thị sản phẩm hot
//
// 3. PHIÊN BẢN 3: Sản phẩm nổi bật
//    - Lấy từ TbProduct.IsFeature = true
//    - Phù hợp: Admin tự chọn sản phẩm nổi bật
//
// 4. PHIÊN BẢN 4: Sản phẩm giảm giá thực tế
//    - Kiểm tra PriceSale < Price
//    - Phù hợp: Chỉ hiện sản phẩm thực sự giảm giá
//
// 5. PHIÊN BẢN 5: Kết hợp nhiều tiêu chí
//    - Ưu tiên: Feature > Sale > Bán chạy
//    - Phù hợp: Website muốn đa dạng sản phẩm
//
// ========================================