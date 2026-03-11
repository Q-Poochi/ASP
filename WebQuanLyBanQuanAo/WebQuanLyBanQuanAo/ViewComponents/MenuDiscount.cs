using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Data;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuDiscount : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public MenuDiscount(ApplicationDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var items = _context.TbDiscounts
                .Where(x => x.IsActive &&
                            (x.EndDate == null || x.EndDate >= DateTime.Now) &&
                            (x.UsageLimit == null || x.UsedCount < x.UsageLimit))
                .OrderByDescending(x => x.Value) // Ưu tiên giảm nhiều hiện trước
                .Take(4)
                .ToList();

            return View(items);
        }
    }
}