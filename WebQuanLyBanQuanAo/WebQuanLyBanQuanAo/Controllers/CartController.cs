using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebQuanLyBanQuanAo.Services;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using WebQuanLyBanQuanAo.Extensions;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ApplicationDbContext _context;

        public CartController(ICartService cartService, ApplicationDbContext context)
        {
            _cartService = cartService;
            _context = context;
        }

        // --- HÀM HỖ TRỢ ---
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

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // ================= GET: /Cart (Xem giỏ hàng) =================
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var sessionId = GetSessionId();

            var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

            // Return empty view or handle null cart in View
            return View(cart);
        }

        // ================= POST: /Cart/AddToCart =================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int? detailProductId, int quantity = 1)
        {
            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();

                // Logic check variant. Relax this if you have products without variants.
                if (!detailProductId.HasValue || detailProductId.Value <= 0)
                {
                    // Optional: Check if product actually has variants before erroring
                    // For now, assuming all products require a detail selection
                    return Json(new { success = false, message = "Vui lòng chọn size và màu sắc" });
                }

                if (quantity < 1)
                {
                    return Json(new { success = false, message = "Số lượng phải ít nhất là 1" });
                }

                var result = await _cartService.AddToCartAsync(userId, sessionId, productId, detailProductId.Value, quantity);

                if (result)
                {
                    var count = await _cartService.GetCartItemCountAsync(userId, sessionId);
                    return Json(new { success = true, message = "Đã thêm vào giỏ hàng", count = count });
                }

                return Json(new { success = false, message = "Không thể thêm vào giỏ hàng (có thể do hết hàng)" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ================= POST: /Cart/UpdateQuantity =================
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            try
            {
                if (request == null || request.Quantity < 1)
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

                var validation = await _cartService.ValidateCartItemAsync(request.CartDetailId, request.Quantity);
                if (!validation.Success)
                {
                    return Json(new
                    {
                        success = false,
                        message = validation.Message,
                        maxQuantity = validation.MaxQuantity
                    });
                }

                var result = await _cartService.UpdateQuantityAsync(request.CartDetailId, request.Quantity);
                if (result)
                {
                    var userId = GetUserId();
                    var sessionId = GetSessionId();
                    var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

                    return Json(new
                    {
                        success = true,
                        totalAmount = cart?.TotalAmount ?? 0,
                        message = "Cập nhật thành công"
                    });
                }

                return Json(new { success = false, message = "Lỗi khi cập nhật giỏ hàng" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= POST: /Cart/Remove =================
        [HttpPost]
        public async Task<IActionResult> Remove([FromBody] RemoveItemRequest request)
        {
            try
            {
                if (request == null) return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

                var result = await _cartService.RemoveFromCartAsync(request.CartDetailId);
                if (result)
                {
                    var userId = GetUserId();
                    var sessionId = GetSessionId();
                    var count = await _cartService.GetCartItemCountAsync(userId, sessionId);
                    var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

                    return Json(new
                    {
                        success = true,
                        count = count,
                        totalAmount = cart?.TotalAmount ?? 0,
                        message = "Đã xóa sản phẩm"
                    });
                }

                return Json(new { success = false, message = "Không thể xóa sản phẩm" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= POST: /Cart/Clear =================
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();
                var result = await _cartService.ClearCartAsync(userId, sessionId);

                if (result)
                {
                    return RedirectToAction("Index");
                }
                TempData["Error"] = "Không thể xóa giỏ hàng";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ================= GET: /Cart/GetCount =================
        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();
                var count = await _cartService.GetCartItemCountAsync(userId, sessionId);
                return Json(new { count });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }

        // ================= POST: /Cart/ApplyDiscount =================
        [HttpPost]
        public async Task<IActionResult> ApplyDiscount(string code)
        {
            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();

                var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);

                if (cart == null || cart.TbCartDetails == null || !cart.TbCartDetails.Any())
                {
                    return Json(new { success = false, msg = "Giỏ hàng đang trống!" });
                }

                var totalOrder = cart.TotalAmount;

                var discount = await _context.TbDiscounts.FirstOrDefaultAsync(x => x.Code == code && x.IsActive);

                if (discount == null)
                    return Json(new { success = false, msg = "Mã giảm giá không tồn tại!" });

                if (discount.EndDate.HasValue && discount.EndDate < DateTime.Now)
                    return Json(new { success = false, msg = "Mã giảm giá đã hết hạn!" });

                if (discount.UsageLimit.HasValue && discount.UsedCount >= discount.UsageLimit)
                    return Json(new { success = false, msg = "Mã này đã hết lượt sử dụng!" });

                if (discount.MinOrderAmount.HasValue && totalOrder < discount.MinOrderAmount)
                    return Json(new { success = false, msg = $"Đơn hàng cần tối thiểu {discount.MinOrderAmount.Value:N0}đ để dùng mã này!" });

                decimal discountAmount = 0;
                if (discount.Type == 1) // Percentage
                {
                    discountAmount = totalOrder * (discount.Value / 100);
                    if (discount.MaxDiscountAmount.HasValue && discountAmount > discount.MaxDiscountAmount)
                        discountAmount = discount.MaxDiscountAmount.Value;
                }
                else // Fixed Amount
                {
                    discountAmount = discount.Value;
                }

                if (discountAmount > totalOrder) discountAmount = totalOrder;

                HttpContext.Session.SetString("DiscountCode", code);
                HttpContext.Session.SetString("DiscountAmount", discountAmount.ToString());

                return Json(new
                {
                    success = true,
                    msg = $"Áp dụng mã thành công! Bạn được giảm {discountAmount:N0}đ",
                    discountAmount = discountAmount,
                    newTotal = totalOrder - discountAmount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = $"Lỗi áp dụng mã: {ex.Message}" });
            }
        }
    }

    // --- DTO Models ---
    public class UpdateQuantityRequest
    {
        public int CartDetailId { get; set; }
        public int Quantity { get; set; }
    }

    public class RemoveItemRequest
    {
        public int CartDetailId { get; set; }
    }
}