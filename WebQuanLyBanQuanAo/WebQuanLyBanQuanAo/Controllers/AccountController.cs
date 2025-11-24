using Microsoft.AspNetCore.Mvc;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
