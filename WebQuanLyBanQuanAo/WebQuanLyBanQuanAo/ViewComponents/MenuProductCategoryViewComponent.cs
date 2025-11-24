using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data; // QUAN TRỌNG: Dùng namespace chứa ApplicationDbContext

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuProductCategoryViewComponent : ViewComponent
    {
        // 1. Khai báo biến là ApplicationDbContext
        private readonly ApplicationDbContext _context;

        // 2. Constructor PHẢI nhận vào ApplicationDbContext (để khớp với Program.cs)
        public MenuProductCategoryViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy danh mục sản phẩm từ database
            var productCategories = await _context.TbProductCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Position)
                .ToListAsync();

            return View(productCategories);
        }
    }
}