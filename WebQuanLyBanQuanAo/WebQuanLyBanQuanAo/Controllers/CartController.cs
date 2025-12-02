using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Services;
using System.Security.Claims;

namespace WebQuanLyBanQuanAo.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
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

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var sessionId = GetSessionId();
            var cart = await _cartService.GetCartWithDetailsAsync(userId, sessionId);
            return View(cart);
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromForm] int productId, [FromForm] int? detailProductId, [FromForm] int quantity = 1)
        {
            try
            {
                Console.WriteLine($"[AddToCart] ProductID: {productId}, DetailProductID: {detailProductId}, Quantity: {quantity}");

                var userId = GetUserId();
                var sessionId = GetSessionId();

                Console.WriteLine($"[AddToCart] UserID: {userId}, SessionID: {sessionId}");

                // ✅ KIỂM TRA NULL
                if (!detailProductId.HasValue || detailProductId.Value <= 0)
                {
                    Console.WriteLine("[AddToCart] DetailProductID is null or invalid!");
                    return Json(new { success = false, message = "Vui lòng chọn size và màu sắc" });
                }

                if (quantity < 1)
                {
                    return Json(new { success = false, message = "Số lượng phải ít nhất là 1" });
                }

                var result = await _cartService.AddToCartAsync(userId, sessionId, productId, detailProductId.Value, quantity);

                Console.WriteLine($"[AddToCart] Result: {result}");

                if (result)
                {
                    TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng";
                    return Json(new { success = true, message = "Đã thêm vào giỏ hàng" });
                }

                return Json(new { success = false, message = "Không thể thêm vào giỏ hàng" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AddToCart] Exception: {ex.Message}");
                Console.WriteLine($"[AddToCart] StackTrace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            try
            {
                Console.WriteLine($"[UpdateQuantity] CartDetailID: {request.CartDetailId}, Quantity: {request.Quantity}");

                // ✅ VALIDATE TRƯỚC KHI UPDATE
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
                    return Json(new { success = true });
                }

                return Json(new { success = false, message = "Không thể cập nhật số lượng" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateQuantity] Exception: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: /Cart/Remove
        [HttpPost]
        public async Task<IActionResult> Remove([FromBody] RemoveItemRequest request)
        {
            try
            {
                Console.WriteLine($"[Remove] CartDetailID: {request.CartDetailId}");

                var result = await _cartService.RemoveFromCartAsync(request.CartDetailId);

                if (result)
                {
                    TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng";
                    return Json(new { success = true });
                }

                return Json(new { success = false, message = "Không thể xóa sản phẩm" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Remove] Exception: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        // POST: /Cart/Clear
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            try
            {
                var userId = GetUserId();
                var sessionId = GetSessionId();

                Console.WriteLine($"[Clear] UserID: {userId}, SessionID: {sessionId}");

                var result = await _cartService.ClearCartAsync(userId, sessionId);

                if (result)
                {
                    TempData["Success"] = "Đã xóa tất cả sản phẩm trong giỏ hàng";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Không thể xóa giỏ hàng";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Clear] Exception: {ex.Message}");
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // GET: /Cart/GetCount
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
            catch (Exception ex)
            {
                Console.WriteLine($"[GetCount] Exception: {ex.Message}");
                return Json(new { count = 0 });
            }
        }
    }


    // ✅ REQUEST MODELS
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