using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Đã có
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
        private readonly IConfiguration _configuration;

        public CheckoutController(ApplicationDbContext context, ICartService cartService, IConfiguration configuration)
        {
            _context = context;
            _cartService = cartService;
            _configuration = configuration;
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
                PaymentMethod = "COD" // Mặc định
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
            var discountSession = HttpContext.Session.GetString("DiscountAmount");
            decimal discount = 0;
            if (!string.IsNullOrEmpty(discountSession))
            {
                decimal.TryParse(discountSession, out discount);
            }
            ViewBag.Discount = discount;

            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            try
            {
                // 1. Validate đăng nhập
                if (!User.Identity!.IsAuthenticated)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = false, message = "Phiên đăng nhập đã hết hạn.", requireLogin = true });
                    }
                    TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt hàng.";
                    return RedirectToAction("Login", "Account", new { returnUrl = "/Checkout" });
                }

                // 2. Validate dữ liệu đầu vào
                if (!ModelState.IsValid)
                {
                    // ... (Giữ nguyên logic trả về lỗi validation của bạn) ...
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    return Json(new { success = false, message = "Thông tin không hợp lệ: " + string.Join(", ", errors) });
                }

                // 3. Lấy giỏ hàng và Validate tồn kho
                var userId = GetUserId();
                var sessionId = GetSessionId();
                var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

                if (cart == null || !cart.TbCartDetails.Any())
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = "Giỏ hàng của bạn đang trống" });

                    TempData["Error"] = "Giỏ hàng của bạn đang trống";
                    return RedirectToAction("Index", "Cart");
                }

                // Check tồn kho
                foreach (var item in cart.TbCartDetails)
                {
                    if (item.DetailProduct == null || item.DetailProduct.Quantity < item.Quantity)
                    {
                        var errorMsg = $"Sản phẩm '{item.Product?.Title}' đã hết hàng hoặc không đủ số lượng";
                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                            return Json(new { success = false, message = errorMsg });

                        TempData["Error"] = errorMsg;
                        return RedirectToAction("Index", "Cart");
                    }
                }

                // ============================================================
                // 👇 [SỬA ĐỔI] LOGIC TÍNH TOÁN TIỀN VÀ GIẢM GIÁ TẠI ĐÂY 👇
                // ============================================================

                // A. Lấy thông tin giảm giá từ Session
                var discountSession = HttpContext.Session.GetString("DiscountAmount");
                var discountCode = HttpContext.Session.GetString("DiscountCode"); // Lưu mã code nếu cần
                decimal discount = 0;

                if (!string.IsNullOrEmpty(discountSession))
                {
                    decimal.TryParse(discountSession, out discount);
                }

                // B. Tính toán tổng tiền cuối cùng
                decimal shippingFee = 30000; // Hoặc lấy từ model.ShippingFee
                decimal finalAmount = (cart.TotalAmount + shippingFee) - discount;

                // Đảm bảo không âm tiền
                if (finalAmount < 0) finalAmount = 0;

                // C. Tạo đơn hàng (Order)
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

                    // Các trường tiền tệ
                    TotalAmount = cart.TotalAmount,   // Tổng tiền hàng (chưa ship, chưa giảm)
                    ShippingFee = shippingFee,        // Phí ship
                    Discount = discount,        // Số tiền được giảm (Lưu ý tên cột trong DB của bạn là Discount hay DiscountAmount)
                    FinalAmount = finalAmount,        // Tổng thanh toán thực tế

                    PaymentMethod = model.PaymentMethod!,
                    PaymentStatus = "Pending",
                    OrderStatus = "Pending",
                    OrderDate = DateTime.Now,
                    CreatedBy = userId ?? "Guest"
                };

                _context.TbOrders.Add(order);
                await _context.SaveChangesAsync();

                // 4. Lưu chi tiết đơn hàng & Trừ tồn kho (Giữ nguyên)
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
                        Discount = 0 // Chiết khấu từng sản phẩm (nếu có)
                    };
                    _context.TbOrderDetails.Add(orderDetail);

                    // Trừ tồn kho
                    item.DetailProduct.Quantity -= item.Quantity;
                    _context.Update(item.DetailProduct);
                }

                await _context.SaveChangesAsync();

                // 5. Xóa giỏ hàng & Xóa Session giảm giá
                await _cartService.ClearCartAsync(userId, sessionId);

                // 👇 QUAN TRỌNG: Xóa session giảm giá sau khi dùng xong
                HttpContext.Session.Remove("DiscountAmount");
                HttpContext.Session.Remove("DiscountCode");


                // ==========================================
                // 6. Xử lý thanh toán VNPay (Giữ nguyên logic cũ)
                // ==========================================
                if (model.PaymentMethod == "VNPay")
                {
                    var vnPayModel = new VnPayLibrary();
                    vnPayModel.AddRequestData("vnp_Version", _configuration["VnPay:Version"]);
                    vnPayModel.AddRequestData("vnp_Command", _configuration["VnPay:Command"]);
                    vnPayModel.AddRequestData("vnp_TmnCode", _configuration["VnPay:TmnCode"]);

                    // VNPay yêu cầu số tiền nhân 100. Dùng FinalAmount đã tính ở trên
                    vnPayModel.AddRequestData("vnp_Amount", ((long)(order.FinalAmount * 100)).ToString());

                    vnPayModel.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    vnPayModel.AddRequestData("vnp_CurrCode", _configuration["VnPay:CurrCode"]);
                    vnPayModel.AddRequestData("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
                    vnPayModel.AddRequestData("vnp_Locale", _configuration["VnPay:Locale"]);
                    vnPayModel.AddRequestData("vnp_OrderInfo", "Thanh toan don hang:" + order.OrderCode);
                    vnPayModel.AddRequestData("vnp_OrderType", "other");
                    vnPayModel.AddRequestData("vnp_ReturnUrl", _configuration["VnPay:ReturnUrl"]);
                    vnPayModel.AddRequestData("vnp_TxnRef", order.OrderCode);

                    string paymentUrl = vnPayModel.CreateRequestUrl(_configuration["VnPay:BaseUrl"], _configuration["VnPay:HashSecret"]);

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true, paymentUrl = paymentUrl, isRedirect = true });
                    }
                    return Redirect(paymentUrl);
                }

                // COD - Trả về thành công
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Đặt hàng thành công!", orderCode = order.OrderCode });
                }

                return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Checkout] Error: {ex.Message}");
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
                }
                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng";
                return RedirectToAction("Index");
            }
        }

        // ✅ HÀM CALLBACK NHẬN KẾT QUẢ TỪ VNPAY
        // GET: /Checkout/PaymentCallback
        [HttpGet]
        public async Task<IActionResult> PaymentCallback()
        {
            var response = Request.Query;
            if (response.Count == 0)
            {
                TempData["Error"] = "Lỗi xử lý thanh toán VNPay.";
                return RedirectToAction("Index");
            }

            var vnPayLibrary = new VnPayLibrary();
            foreach (var (key, value) in response)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnPayLibrary.AddResponseData(key, value.ToString());
                }
            }

            string vnp_SecureHash = vnPayLibrary.GetResponseData("vnp_SecureHash");
            string vnp_ResponseCode = vnPayLibrary.GetResponseData("vnp_ResponseCode");
            string vnp_TxnRef = vnPayLibrary.GetResponseData("vnp_TxnRef"); // OrderCode
            string vnp_HashSecret = _configuration["VnPay:HashSecret"];

            bool checkSignature = vnPayLibrary.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

            if (checkSignature)
            {
                var order = await _context.TbOrders.FirstOrDefaultAsync(x => x.OrderCode == vnp_TxnRef);
                if (order != null)
                {
                    if (vnp_ResponseCode == "00")
                    {
                        // ✅ Thanh toán thành công
                        order.PaymentStatus = "Paid"; // Cập nhật trạng thái đã thanh toán
                        _context.Update(order);
                        await _context.SaveChangesAsync();

                        TempData["Success"] = "Thanh toán VNPay thành công!";
                        return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
                    }
                    else
                    {
                        // ❌ Thanh toán thất bại
                        order.PaymentStatus = "Failed"; // Hoặc "Payment Failed"
                        _context.Update(order);
                        await _context.SaveChangesAsync();

                        TempData["Error"] = $"Lỗi thanh toán VNPay (Mã lỗi: {vnp_ResponseCode})";
                        // Có thể redirect về trang OrderSuccess nhưng hiện thông báo lỗi, hoặc về trang Checkout
                        return RedirectToAction("Index");
                    }
                }
            }
            else
            {
                TempData["Error"] = "Có lỗi xảy ra (Sai chữ ký bảo mật)";
            }

            return RedirectToAction("Index");
        }

        // GET: /Checkout/OrderSuccess/{orderCode}
        [HttpGet]
        [Route("Checkout/OrderSuccess/{orderCode}")]
        public async Task<IActionResult> OrderSuccess(string orderCode)
        {
            if (!User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _context.TbOrders
                .Include(o => o.TbOrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null) return NotFound();

            var userId = GetUserId();
            if (order.UserID != userId) return Forbid();

            return View(order);
        }

        private string GenerateOrderCode()
        {
            return "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
        }
    }
}