using Microsoft.EntityFrameworkCore;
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

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ... (Giữ nguyên phần GetOrCreateCartAsync không thay đổi) ...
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

        /// <summary>
        /// ✅ ĐÃ FIX: Tính toán giá chính xác từ DetailProduct (PriceAdjustment)
        /// </summary>
        public async Task<bool> AddToCartAsync(string? userId, string? sessionId, int productId, int detailProductId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId, sessionId);
                if (cart == null) return false;

                // Load sản phẩm chi tiết + thông tin sản phẩm cha
                var detailProduct = await _context.TbDetailProducts
                    .Include(dp => dp.Product)
                    .FirstOrDefaultAsync(dp => dp.Id == detailProductId);

                if (detailProduct == null) return false;

                // Kiểm tra tồn kho
                if (detailProduct.Quantity < quantity) return false;

                // Kiểm tra sản phẩm đã có trong giỏ chưa
                var existingItem = cart.TbCartDetails.FirstOrDefault(cd => cd.DetailProductID == detailProductId);

                // --- BẮT ĐẦU LOGIC TÍNH GIÁ ĐÃ FIX ---
                decimal finalPrice = detailProduct.PriceAdjustment ?? 0; // 1. Lấy giá gốc của biến thể

                // 2. Kiểm tra logic khuyến mãi (tương tự như trong Model của bạn)
                if (detailProduct.SalePrice.HasValue && detailProduct.SalePrice > 0)
                {
                    var now = DateTime.Now;
                    bool isSaleActive = true;
                    // Check ngày bắt đầu
                    if (detailProduct.SaleStartDate.HasValue && now < detailProduct.SaleStartDate) isSaleActive = false;
                    // Check ngày kết thúc
                    if (detailProduct.SaleEndDate.HasValue && now > detailProduct.SaleEndDate) isSaleActive = false;

                    // Check giá sale có nhỏ hơn giá gốc không (tùy chọn)
                    if (detailProduct.SalePrice >= finalPrice) isSaleActive = false;

                    if (isSaleActive)
                    {
                        finalPrice = detailProduct.SalePrice.Value;
                    }
                }

                // 3. Fallback: Nếu giá vẫn bằng 0 (do data lỗi), thử lấy giá của sản phẩm cha
                if (finalPrice == 0 && detailProduct.Product != null)
                {
                    // Kiểm tra nếu có giá Sale thì lấy, ngược lại lấy giá gốc
                    if (detailProduct.Product.PriceSale.HasValue)
                    {
                        finalPrice = detailProduct.Product.PriceSale.Value;
                    }
                    else
                    {
                        // Vì Price trong TbProduct là kiểu decimal (không null) nên gán trực tiếp
                        finalPrice = detailProduct.Product.Price;
                    }
                }
                // --- KẾT THÚC LOGIC TÍNH GIÁ ---

                if (existingItem != null)
                {
                    var newQuantity = existingItem.Quantity + quantity;
                    if (newQuantity > detailProduct.Quantity) return false;

                    existingItem.Quantity = newQuantity;
                    // Tùy chọn: Có cập nhật lại giá mới nhất khi thêm thêm số lượng hay không?
                    // existingItem.Price = finalPrice; 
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
                        Price = finalPrice, // ✅ Gán giá trị đã tính toán chuẩn xác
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
                return cart?.TbCartDetails.Sum(x => x.Quantity) ?? 0; // Đếm tổng số lượng item thay vì tổng dòng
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
                var sessionCart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.SessionID == sessionId && c.UserID == null && c.IsActive);

                if (sessionCart == null || !sessionCart.TbCartDetails.Any()) return;

                var userCart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.UserID == userId && c.IsActive);

                if (userCart == null)
                {
                    sessionCart.UserID = userId;
                    sessionCart.SessionID = null;
                    sessionCart.ModifiedDate = DateTime.Now;
                }
                else
                {
                    foreach (var sItem in sessionCart.TbCartDetails)
                    {
                        var uItem = userCart.TbCartDetails.FirstOrDefault(x => x.DetailProductID == sItem.DetailProductID);
                        if (uItem != null)
                        {
                            uItem.Quantity += sItem.Quantity;
                        }
                        else
                        {
                            // Clone item sang giỏ user
                            var newItem = new TbCartDetail
                            {
                                CartID = userCart.CartID,
                                ProductID = sItem.ProductID,
                                DetailProductID = sItem.DetailProductID,
                                Quantity = sItem.Quantity,
                                Price = sItem.Price, // Giữ nguyên giá lúc thêm vào giỏ
                                AddedDate = DateTime.Now
                            };
                            userCart.TbCartDetails.Add(newItem);
                        }
                    }
                    // Xóa giỏ session cũ (hoặc set Inactive, ở đây chọn xóa chi tiết giỏ session để sạch data)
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