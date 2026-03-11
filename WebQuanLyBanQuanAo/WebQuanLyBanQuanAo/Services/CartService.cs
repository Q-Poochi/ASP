using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Services
{
    public interface ICartService
    {
        Task<TbCart?> GetCartWithDetailsAsync(string? userId, string? sessionId);
        Task<bool> AddToCartAsync(string? userId, string? sessionId, int productId, int detailProductId, int quantity);
        Task<bool> UpdateQuantityAsync(int cartDetailId, int quantity);
        Task<bool> RemoveFromCartAsync(int cartDetailId);
        Task<bool> ClearCartAsync(string? userId, string? sessionId);
        Task<int> GetCartItemCountAsync(string? userId, string? sessionId);
        Task<(bool Success, string Message, int MaxQuantity)> ValidateCartItemAsync(int cartDetailId, int quantity);
        Task MergeSessionCartToUserAsync(string sessionId, string userId);
    }

    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Hàm lấy hoặc tạo giỏ hàng mới
        private async Task<TbCart?> GetOrCreateCartAsync(string? userId, string? sessionId)
        {
            TbCart? cart = null;

            if (!string.IsNullOrEmpty(userId))
            {
                cart = await _context.TbCarts
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.Product)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.Color)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.Size)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.ProductImages)
                    .FirstOrDefaultAsync(c => c.UserID == userId && c.IsActive);

                if (cart == null)
                {
                    cart = new TbCart { UserID = userId, SessionID = null, CreateDate = DateTime.Now, IsActive = true };
                    _context.TbCarts.Add(cart);
                    await _context.SaveChangesAsync();
                }
                return cart;
            }

            if (!string.IsNullOrEmpty(sessionId))
            {
                cart = await _context.TbCarts
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.Product)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.Color)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.Size)
                    .Include(c => c.TbCartDetails).ThenInclude(cd => cd.DetailProduct).ThenInclude(dp => dp.ProductImages)
                    .FirstOrDefaultAsync(c => c.SessionID == sessionId && c.UserID == null && c.IsActive);

                if (cart == null)
                {
                    cart = new TbCart { UserID = null, SessionID = sessionId, CreateDate = DateTime.Now, IsActive = true };
                    _context.TbCarts.Add(cart);
                    await _context.SaveChangesAsync();
                }
                return cart;
            }
            return null;
        }

        public async Task<TbCart?> GetCartWithDetailsAsync(string? userId, string? sessionId)
        {
            return await GetOrCreateCartAsync(userId, sessionId);
        }

        public async Task<bool> AddToCartAsync(string? userId, string? sessionId, int productId, int detailProductId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId, sessionId);
                if (cart == null) return false;

                // Lấy thông tin chi tiết sản phẩm và sản phẩm cha
                var detailProduct = await _context.TbDetailProducts
                    .Include(dp => dp.Product)
                    .FirstOrDefaultAsync(dp => dp.Id == detailProductId);

                if (detailProduct == null) return false;

                // Kiểm tra tồn kho
                if (detailProduct.Quantity < quantity) return false;

                // Kiểm tra xem sản phẩm đã có trong giỏ chưa
                var existingItem = cart.TbCartDetails.FirstOrDefault(cd => cd.DetailProductID == detailProductId);

                // --- LOGIC TÍNH GIÁ (QUAN TRỌNG) ---
                decimal finalPrice = detailProduct.PriceAdjustment ?? 0;

                // 1. Kiểm tra giá khuyến mãi của biến thể
                if (detailProduct.SalePrice.HasValue && detailProduct.SalePrice > 0)
                {
                    var now = DateTime.Now;
                    bool isSaleActive = true;
                    if (detailProduct.SaleStartDate.HasValue && now < detailProduct.SaleStartDate) isSaleActive = false;
                    if (detailProduct.SaleEndDate.HasValue && now > detailProduct.SaleEndDate) isSaleActive = false;
                    // Nếu giá sale cao hơn giá gốc thì bỏ qua (tùy logic business)
                    if (detailProduct.SalePrice >= finalPrice && finalPrice > 0) isSaleActive = false;

                    if (isSaleActive)
                    {
                        finalPrice = detailProduct.SalePrice.Value;
                    }
                }

                // 2. Nếu biến thể không có giá riêng (bằng 0), lấy giá từ sản phẩm cha
                if (finalPrice == 0 && detailProduct.Product != null)
                {
                    // Ưu tiên giá Sale của cha nếu có
                    if (detailProduct.Product.PriceSale.HasValue && detailProduct.Product.PriceSale > 0)
                    {
                        finalPrice = detailProduct.Product.PriceSale.Value;
                    }
                    else
                    {
                        finalPrice = detailProduct.Product.Price;
                    }
                }
                // -----------------------------

                if (existingItem != null)
                {
                    var newQuantity = existingItem.Quantity + quantity;
                    if (newQuantity > detailProduct.Quantity) return false;

                    existingItem.Quantity = newQuantity;
                    // existingItem.Price = finalPrice; // Uncomment nếu muốn cập nhật lại giá mới nhất khi thêm lại
                    existingItem.AddedDate = DateTime.Now;
                }
                else
                {
                    var cartDetail = new TbCartDetail
                    {
                        CartID = cart.CartID,
                        ProductID = productId,
                        DetailProductID = detailProductId,
                        Quantity = quantity,
                        Price = finalPrice,
                        AddedDate = DateTime.Now
                    };
                    _context.TbCartDetails.Add(cartDetail);
                }

                cart.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CartService] Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQuantityAsync(int cartDetailId, int quantity)
        {
            try
            {
                var cartDetail = await _context.TbCartDetails
                    .Include(cd => cd.DetailProduct)
                    .FirstOrDefaultAsync(cd => cd.CartDetailID == cartDetailId);

                if (cartDetail == null || quantity < 1) return false;
                if (cartDetail.DetailProduct != null && quantity > cartDetail.DetailProduct.Quantity) return false;

                cartDetail.Quantity = quantity;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveFromCartAsync(int cartDetailId)
        {
            try
            {
                var cartDetail = await _context.TbCartDetails.FindAsync(cartDetailId);
                if (cartDetail == null) return false;

                _context.TbCartDetails.Remove(cartDetail);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ClearCartAsync(string? userId, string? sessionId)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId, sessionId);
                if (cart == null) return false;

                _context.TbCartDetails.RemoveRange(cart.TbCartDetails);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetCartItemCountAsync(string? userId, string? sessionId)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId, sessionId);
                return cart?.TbCartDetails.Sum(x => x.Quantity) ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<(bool Success, string Message, int MaxQuantity)> ValidateCartItemAsync(int cartDetailId, int quantity)
        {
            try
            {
                var cartDetail = await _context.TbCartDetails
                    .Include(cd => cd.DetailProduct)
                    .FirstOrDefaultAsync(cd => cd.CartDetailID == cartDetailId);

                if (cartDetail == null) return (false, "Sản phẩm không tồn tại", 0);
                if (quantity < 1) return (false, "Số lượng tối thiểu là 1", 0);

                var available = cartDetail.DetailProduct?.Quantity ?? 0;
                if (quantity > available) return (false, $"Kho chỉ còn {available} sản phẩm", available);

                return (true, "OK", available);
            }
            catch
            {
                return (false, "Lỗi hệ thống", 0);
            }
        }

        public async Task MergeSessionCartToUserAsync(string sessionId, string userId)
        {
            try
            {
                // 1. Tìm giỏ hàng Session (Guest)
                var sessionCart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.SessionID == sessionId && c.UserID == null && c.IsActive);

                if (sessionCart == null || !sessionCart.TbCartDetails.Any()) return;

                // 2. Tìm giỏ hàng User (Đăng nhập)
                var userCart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.UserID == userId && c.IsActive);

                if (userCart == null)
                {
                    // Nếu User chưa có giỏ hàng -> Chuyển quyền sở hữu giỏ Session cho User
                    sessionCart.UserID = userId;
                    sessionCart.SessionID = null; // Xóa SessionID
                    sessionCart.ModifiedDate = DateTime.Now;
                }
                else
                {
                    // Nếu User đã có giỏ hàng -> Gộp từng món
                    foreach (var sItem in sessionCart.TbCartDetails)
                    {
                        var uItem = userCart.TbCartDetails.FirstOrDefault(x => x.DetailProductID == sItem.DetailProductID);
                        if (uItem != null)
                        {
                            // Đã có -> Cộng dồn
                            uItem.Quantity += sItem.Quantity;
                        }
                        else
                        {
                            // Chưa có -> Tạo mới (Clone từ giỏ session)
                            var newItem = new TbCartDetail
                            {
                                CartID = userCart.CartID,
                                ProductID = sItem.ProductID,
                                DetailProductID = sItem.DetailProductID,
                                Quantity = sItem.Quantity,
                                Price = sItem.Price,
                                AddedDate = DateTime.Now
                            };
                            userCart.TbCartDetails.Add(newItem);
                        }
                    }

                    // Xóa sạch giỏ hàng Session cũ sau khi đã gộp xong
                    _context.TbCartDetails.RemoveRange(sessionCart.TbCartDetails);
                    _context.TbCarts.Remove(sessionCart);

                    userCart.ModifiedDate = DateTime.Now;
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Merge: {ex.Message}");
            }
        }
    }
}