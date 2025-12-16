using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Models;

namespace WebQuanLyBanQuanAo.ViewComponents
{
    public class UserMenuViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserMenuViewComponent> _logger;

        public UserMenuViewComponent(
            UserManager<ApplicationUser> userManager,
            ILogger<UserMenuViewComponent> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            _logger.LogInformation("[UserMenu] Checking authentication...");

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);

                if (user != null)
                {
                    _logger.LogInformation($"[UserMenu] ✅ User: {user.Email}, FullName: {user.FullName}");
                    return View("LoggedIn", user);
                }

                _logger.LogWarning("[UserMenu] ⚠️ User is null");
            }

            _logger.LogInformation("[UserMenu] Not authenticated");
            return View("Default");
        }
    }
}