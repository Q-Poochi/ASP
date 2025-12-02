using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using System.Linq;
using System.Threading.Tasks;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class FooterCategoriesViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public FooterCategoriesViewComponent(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _db.TbProductCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Position)
                .Take(6) // Chỉ lấy 6 danh mục để hiển thị
                .ToListAsync();

            return View(categories);
        }
    }
}