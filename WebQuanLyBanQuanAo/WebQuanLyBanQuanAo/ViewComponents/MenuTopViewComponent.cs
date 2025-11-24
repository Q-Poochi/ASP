using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using System.Linq;
using System.Threading.Tasks;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class MenuTopViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _dbconnect;

        public MenuTopViewComponent(ApplicationDbContext context)
        {
            _dbconnect = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _dbconnect.TbCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Position)
                .ToListAsync();

            return View(categories);
        }
    }
}