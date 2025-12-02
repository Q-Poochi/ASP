using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuSaleOffViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public MenuSaleOffViewComponent(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products = await _db.TbProducts
                .Include(x => x.TbProductImages)
                .Where(x => x.IsActive && x.IsSale)
                .OrderByDescending(x => x.CreateDate)
                .Take(8)
                .ToListAsync();

            return View(products);
        }
    }
}