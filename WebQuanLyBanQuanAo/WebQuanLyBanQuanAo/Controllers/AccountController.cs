using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Models;
using WebQuanLyBanQuanAo.Services;
using WebQuanLyBanQuanAo.ViewModels;
using WebQuanLyBanQuanAo.Models.ViewModels;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly ICartService _cartService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            ICartService cartService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _cartService = cartService;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // Capture SessionID before login
                string sessionId = HttpContext.Session.GetString("SessionID");

                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false
                );

                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");

                    // Get User from DB
                    var user = await _userManager.FindByEmailAsync(model.Email);

                    // Merge Cart
                    await MergeSessionCartToUser(user, sessionId);

                    // Check Role for Redirection
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl + (returnUrl.Contains("?") ? "&" : "?") + "loginSuccess=true");
                    }

                    return RedirectToAction("Index", "Home", new { loginSuccess = true });
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToAction(nameof(Lockout));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }
            }

            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                string sessionId = HttpContext.Session.GetString("SessionID");

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    try
                    {
                        await _userManager.AddToRoleAsync(user, "User");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error assigning role: {ex.Message}");
                    }

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    await MergeSessionCartToUser(user, sessionId);

                    TempData["Success"] = "Đăng ký thành công!";
                    return RedirectToAction("Index", "Home", new { registerSuccess = true });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // GET: /Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: /Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                _logger.LogInformation("User changed their password successfully.");
                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Index", "Profile");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var sessionId = HttpContext.Session.GetString("SessionID");

            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");

            if (!string.IsNullOrEmpty(sessionId))
            {
                HttpContext.Session.SetString("SessionID", sessionId);
            }

            return RedirectToAction("Index", "Home", new { logoutSuccess = true });
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return RedirectToAction("Login", "Account", new { error = "Bạn không có quyền truy cập trang này." });
        }

        [HttpGet]
        public IActionResult Lockout()
        {
            return View();
        }

        // ============================================
        // EXTERNAL LOGIN (GOOGLE / FACEBOOK)
        // ============================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        public IActionResult LoginWithGoogle(string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(GoogleDefaults.AuthenticationScheme, redirectUrl);
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public IActionResult LoginWithFacebook(string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(FacebookDefaults.AuthenticationScheme, redirectUrl);
            return Challenge(properties, FacebookDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (remoteError != null)
            {
                TempData["Error"] = $"Lỗi từ nhà cung cấp: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["Error"] = "Không thể lấy thông tin đăng nhập.";
                return RedirectToAction(nameof(Login));
            }

            string sessionId = HttpContext.Session.GetString("SessionID");

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                _logger.LogInformation($"{info.LoginProvider} logged in.");

                var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                await MergeSessionCartToUser(user, sessionId);

                // Check Role for Redirection
                if (user != null && await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }

                return RedirectToLocal(returnUrl);
            }
            if (result.IsLockedOut)
            {
                return RedirectToAction(nameof(Lockout));
            }
            else
            {
          
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                var name = info.Principal.FindFirstValue(ClaimTypes.Name);

                if (string.IsNullOrEmpty(email))
                {
                    TempData["Error"] = "Email không được cung cấp từ nhà cung cấp.";
                    return RedirectToAction(nameof(Login));
                }

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        FullName = name ?? email,
                        EmailConfirmed = true,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    var createResult = await _userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                    {
                        TempData["Error"] = "Không thể tạo tài khoản: " + string.Join(", ", createResult.Errors.Select(e => e.Description));
                        return RedirectToAction(nameof(Login));
                    }

                    await _userManager.AddToRoleAsync(user, "User");
                }

                var addLoginResult = await _userManager.AddLoginAsync(user, info);
                if (addLoginResult.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation($"User created an account using {info.LoginProvider} provider.");

                    await MergeSessionCartToUser(user, sessionId);

                    return RedirectToLocal(returnUrl);
                }

                TempData["Error"] = "Không thể liên kết tài khoản.";
                return RedirectToAction(nameof(Login));
            }
        }


        private async Task MergeSessionCartToUser(ApplicationUser user = null, string explicitSessionId = null)
        {
            try
            {
                var sessionId = explicitSessionId ?? HttpContext.Session.GetString("SessionID");
                var userId = user?.Id ?? _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId) && User.Identity.IsAuthenticated)
                {
                    userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }

                if (!string.IsNullOrEmpty(sessionId) && !string.IsNullOrEmpty(userId))
                {
                    await _cartService.MergeSessionCartToUserAsync(sessionId, userId);
                    HttpContext.Session.Remove("SessionID");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error merging cart.");
            }
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Controllers.HomeController.Index), "Home");
        }
    }
}