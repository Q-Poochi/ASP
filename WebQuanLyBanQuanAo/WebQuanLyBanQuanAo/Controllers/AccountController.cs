using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Facebook;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Models;
using WebQuanLyBanQuanAo.ViewModels;
using WebQuanLyBanQuanAo.Services; // ✅ THÊM DÒNG NÀY

namespace WebQuanLyBanQuanAo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly ICartService _cartService; // ✅ THÊM DÒNG NÀY

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            ICartService cartService) // ✅ THÊM PARAMETER NÀY
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _cartService = cartService; // ✅ THÊM DÒNG NÀY
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        // AccountController.cs - Sửa phần Login

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false
                );

                if (result.Succeeded)
                {
                    // Kiểm tra: Nếu returnUrl bị rỗng (người dùng tự bấm Login) hoặc Url không an toàn
                    if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                    {
                        
                        return Redirect("/");
                        
                    }


                    return Redirect(returnUrl + (returnUrl.Contains("?") ? "&" : "?") + "loginSuccess=true");
                }

                    ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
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
            if (!ModelState.IsValid)
            {
                return View(model);
            }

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

                // ✅ Assign User role
                await _userManager.AddToRoleAsync(user, "User");

                // Auto login after register
                await _signInManager.SignInAsync(user, isPersistent: false);

                // ✅ Merge session cart
                await MergeSessionCartToUser();

                TempData["Success"] = "Đăng ký thành công!";
                return RedirectToAction("Login", "Account", new { registerSuccess = true });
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
            // ✅ LƯU SessionID trước khi logout (để có thể merge cart nếu login lại)
            var sessionId = HttpContext.Session.GetString("SessionID");

            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");

            // ✅ GIỮ LẠI SessionID sau khi logout (KHÔNG XÓA)
            if (!string.IsNullOrEmpty(sessionId))
            {
                HttpContext.Session.SetString("SessionID", sessionId);
                _logger.LogInformation($"Preserved SessionID after logout: {sessionId}");
            }

            return RedirectToAction("Index", "Home", new { logoutSuccess = true });
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return RedirectToAction("Login", "Account", new { error = Uri.EscapeDataString("Email hoặc mật khẩu không đúng") });
           
        }

        // ============================================
        // GOOGLE LOGIN
        // ============================================
        [HttpGet]
        public IActionResult LoginWithGoogle(string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(
                GoogleDefaults.AuthenticationScheme,
                redirectUrl);
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        // ============================================
        // FACEBOOK LOGIN
        // ============================================
        [HttpGet]
        public IActionResult LoginWithFacebook(string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(
                FacebookDefaults.AuthenticationScheme,
                redirectUrl);
            return Challenge(properties, FacebookDefaults.AuthenticationScheme);
        }

        // ============================================
        // EXTERNAL LOGIN CALLBACK
        // ============================================
        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            if (remoteError != null)
            {
                _logger.LogError($"Error from external provider: {remoteError}");
                TempData["Error"] = $"Lỗi từ nhà cung cấp: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                _logger.LogError("Error loading external login information.");
                TempData["Error"] = "Không thể lấy thông tin đăng nhập.";
                return RedirectToAction(nameof(Login));
            }

            var result = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider,
                info.ProviderKey,
                isPersistent: false,
                bypassTwoFactor: true);

            if (result.Succeeded)
            {
                _logger.LogInformation($"User logged in with {info.LoginProvider} provider.");
                await _signInManager.UpdateExternalAuthenticationTokensAsync(info);

                // ✅ Merge session cart
                await MergeSessionCartToUser();

                // ✅ Check role and redirect
                var existingUser = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                if (existingUser != null && await _userManager.IsInRoleAsync(existingUser, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToLocal(returnUrl);
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out.");
                TempData["Error"] = "Tài khoản đã bị khóa.";
                return RedirectToAction(nameof(Login));
            }

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(email))
            {
                _logger.LogError("Email claim not received from external provider.");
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
                    _logger.LogError("Failed to create user from external login.");
                    TempData["Error"] = "Không thể tạo tài khoản: " + string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Login));
                }

                await _userManager.AddToRoleAsync(user, "User");
                _logger.LogInformation($"User created an account using {info.LoginProvider} provider.");
            }

            var addLoginResult = await _userManager.AddLoginAsync(user, info);
            if (addLoginResult.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                await _signInManager.UpdateExternalAuthenticationTokensAsync(info);

                _logger.LogInformation($"User account linked to {info.LoginProvider} provider.");

                // ✅ Merge session cart
                await MergeSessionCartToUser();

                TempData["Success"] = $"Đăng nhập thành công với {info.LoginProvider}!";
                return RedirectToLocal(returnUrl);
            }

            _logger.LogError("Failed to link external login.");
            TempData["Error"] = "Không thể liên kết tài khoản.";
            return RedirectToAction(nameof(Login));
        }

        // ============================================
        // HELPER METHODS
        // ============================================

        /// <summary>
        /// ✅ FIXED: Merge Session Cart to User Cart
        /// Gọi khi: Login, Register, External Login
        /// </summary>
        private async Task MergeSessionCartToUser()
        {
            try
            {
                var sessionId = HttpContext.Session.GetString("SessionID");
                var userId = _userManager.GetUserId(User);

                _logger.LogInformation($"[MergeCart] SessionID: {sessionId}, UserID: {userId}");

                if (!string.IsNullOrEmpty(sessionId) && !string.IsNullOrEmpty(userId))
                {
                    _logger.LogInformation($"[MergeCart] Starting merge from session {sessionId} to user {userId}");

                    await _cartService.MergeSessionCartToUserAsync(sessionId, userId);

                    // ✅ CHỈ XÓA SessionID SAU KHI MERGE THÀNH CÔNG
                    HttpContext.Session.Remove("SessionID");

                    _logger.LogInformation($"[MergeCart] ✅ Successfully merged and removed SessionID");
                }
                else
                {
                    _logger.LogInformation($"[MergeCart] ⚠️ No merge needed (SessionID or UserID missing)");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"[MergeCart] ❌ Error: {ex.Message}");
                _logger.LogError($"[MergeCart] Stack: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Redirect to local URL safely
        /// </summary>
        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}