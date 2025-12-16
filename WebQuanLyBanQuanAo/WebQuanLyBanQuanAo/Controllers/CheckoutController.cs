using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using WebQuanLyBanQuanAo.Models.ViewModels;
using WebQuanLyBanQuanAo.Services;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public CheckoutController(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        private string GetSessionId()
        {
            var sessionId = HttpContext.Session.GetString("SessionID");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("SessionID", sessionId);
            }
            return sessionId;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /Checkout
        public async Task<IActionResult> Index()
        {
            // ⭐ KIỂM TRA ĐĂNG NHẬP
            if (!User.Identity!.IsAuthenticated)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để tiếp tục thanh toán.";
                return RedirectToAction("Login", "Account", new { returnUrl = "/Checkout" });
            }

            var userId = GetUserId();
            var sessionId = GetSessionId();

            var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

            if (cart == null || !cart.TbCartDetails.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống";
                return RedirectToAction("Index", "Cart");
            }

            // Validate stock
            foreach (var item in cart.TbCartDetails)
            {
                if (item.DetailProduct == null || item.DetailProduct.Quantity < item.Quantity)
                {
                    TempData["Error"] = $"Sản phẩm '{item.Product?.Title}' đã hết hàng";
                    return RedirectToAction("Index", "Cart");
                }
            }

            var model = new CheckoutViewModel
            {
                Cart = cart,
                ShippingFee = 30000,
                PaymentMethod = "COD"
            };

            // Pre-fill user info if logged in
            if (userId != null)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    model.CustomerName = user.FullName ?? user.UserName;
                    model.CustomerEmail = user.Email;
                    model.CustomerPhone = user.PhoneNumber;
                }
            }

            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            try
            {
                // ⭐ KIỂM TRA ĐĂNG NHẬP (Bảo mật kép)
                if (!User.Identity!.IsAuthenticated)
                {
                    // Nếu là AJAX request
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.",
                            requireLogin = true
                        });
                    }

                    // Nếu là form submit thông thường
                    TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt hàng.";
                    return RedirectToAction("Login", "Account", new { returnUrl = "/Checkout" });
                }

                if (!ModelState.IsValid)
                {
                    var currentUserId = GetUserId();
                    var currentSessionId = GetSessionId();
                    model.Cart = await _cartService.GetCartWithDetailsAsync(currentUserId, currentSessionId);

                    // Nếu là AJAX
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        var errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList();

                        return Json(new
                        {
                            success = false,
                            message = "Thông tin không hợp lệ: " + string.Join(", ", errors)
                        });
                    }

                    return View("Index", model);
                }

                var userId = GetUserId();
                var sessionId = GetSessionId();
                var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

                if (cart == null || !cart.TbCartDetails.Any())
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Giỏ hàng của bạn đang trống"
                        });
                    }

                    TempData["Error"] = "Giỏ hàng của bạn đang trống";
                    return RedirectToAction("Index", "Cart");
                }

                // Validate stock again before creating order
                foreach (var item in cart.TbCartDetails)
                {
                    if (item.DetailProduct == null || item.DetailProduct.Quantity < item.Quantity)
                    {
                        var errorMsg = $"Sản phẩm '{item.Product?.Title}' đã hết hàng";

                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new
                            {
                                success = false,
                                message = errorMsg
                            });
                        }

                        TempData["Error"] = errorMsg;
                        return RedirectToAction("Index", "Cart");
                    }
                }

                // Create Order
                var order = new TbOrder
                {
                    OrderCode = GenerateOrderCode(),
                    UserID = userId,
                    CustomerName = model.CustomerName!,
                    CustomerPhone = model.CustomerPhone!,
                    CustomerEmail = model.CustomerEmail!,
                    ShippingAddress = model.ShippingAddress!,
                    Ward = model.Ward,
                    District = model.District,
                    Province = model.Province,
                    Note = model.Note,

                    TotalAmount = cart.TotalAmount,
                    ShippingFee = model.ShippingFee,
                    Discount = 0,
                    FinalAmount = cart.TotalAmount + model.ShippingFee,

                    PaymentMethod = model.PaymentMethod!,
                    PaymentStatus = "Pending",
                    OrderStatus = "Pending",

                    OrderDate = DateTime.Now,
                    CreatedBy = userId ?? "Guest"
                };

                _context.TbOrders.Add(order);
                await _context.SaveChangesAsync();

                // Create Order Details & Update Stock
                foreach (var item in cart.TbCartDetails)
                {
                    var orderDetail = new TbOrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        DetailProductID = item.DetailProductID,
                        ProductName = item.Product!.Title,
                        SizeName = item.DetailProduct!.Size?.SizeName,
                        ColorName = item.DetailProduct.Color?.ColorName,
                        ProductImage = item.ImageUrl,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Discount = 0
                    };

                    _context.TbOrderDetails.Add(orderDetail);

                    // Update stock
                    item.DetailProduct.Quantity -= item.Quantity;
                }

                await _context.SaveChangesAsync();

                // Clear cart
                await _cartService.ClearCartAsync(userId, sessionId);

                // Nếu là AJAX request
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = true,
                        message = "Đặt hàng thành công!",
                        orderCode = order.OrderCode,
                        orderId = order.OrderID
                    });
                }

                TempData["Success"] = "Đặt hàng thành công!";
                return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Checkout] Error: {ex.Message}");
                Console.WriteLine($"[Checkout] StackTrace: {ex.StackTrace}");

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = false,
                        message = "Có lỗi xảy ra khi đặt hàng. Vui lòng thử lại."
                    });
                }

                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng";
                return RedirectToAction("Index");
            }
        }

        // GET: /Checkout/OrderSuccess/{orderCode}
        public async Task<IActionResult> OrderSuccess(string orderCode)
        {
            // ⭐ KIỂM TRA ĐĂNG NHẬP
            if (!User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _context.TbOrders
                .Include(o => o.TbOrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null)
                return NotFound();

            // Kiểm tra order có thuộc về user hiện tại không
            var userId = GetUserId();
            if (order.UserID != userId)
            {
                return Forbid();
            }

            return View(order);
        }

        private string GenerateOrderCode()
        {
            return "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
        }
    }
}