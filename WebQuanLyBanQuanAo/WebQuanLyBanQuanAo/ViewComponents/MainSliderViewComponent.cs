using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MainSliderViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public MainSliderViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy danh sách banner có Type = 1 (Slide chính)
            // Sắp xếp theo ID giảm dần (mới nhất lên đầu)
            var items = await _context.TbQuangCaos
                .Where(x => x.Type == 1)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(items);
        }
    }
}