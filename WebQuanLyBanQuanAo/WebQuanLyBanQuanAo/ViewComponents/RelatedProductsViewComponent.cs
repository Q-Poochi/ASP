using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class RelatedProductsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public RelatedProductsViewComponent(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync(int productId, int? categoryId, int take = 4)
        {
            var relatedProducts = await _db.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Size)
                .Include(x => x.TbDetailProducts)
                    .ThenInclude(d => d.Color)
                .Include(x => x.TbProductImages)
                .Where(x => x.IsActive
                    && x.Id != productId // Không lấy sản phẩm hiện tại
                    && (categoryId == null || x.CategoryProductId == categoryId)) // Cùng danh mục
                .OrderByDescending(x => x.CreateDate)
                .Take(take)
                .ToListAsync();

            return View(relatedProducts);
        }
    }
}