using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Services
{
    // ✅ INTERFACE - CHỈ ĐỊNH NGHĨA 1 LẦN DUY NHẤT
    public interface ICartService
    {
        Task<TbCart> GetOrCreateCartAsync(string? userId, string sessionId);
        Task<bool> AddToCartAsync(string? userId, string sessionId, int productId, int detailProductId, int quantity);
        Task<bool> UpdateQuantityAsync(int cartDetailId, int quantity);
        Task<bool> RemoveFromCartAsync(int cartDetailId);
        Task<bool> ClearCartAsync(string? userId, string sessionId);
        Task<TbCart?> GetCartWithDetailsAsync(string? userId, string sessionId);
        Task<int> GetCartItemCountAsync(string? userId, string sessionId);

        // ✅ THÊM METHOD MỚI CHO VALIDATION
        Task<(bool Success, string Message, int MaxQuantity)> ValidateCartItemAsync(int cartDetailId, int requestedQuantity);
    }

    // ✅ IMPLEMENTATION CLASS
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TbCart> GetOrCreateCartAsync(string? userId, string sessionId)
        {
            TbCart? cart;

            if (!string.IsNullOrEmpty(userId))
            {
                cart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.UserID == userId && c.IsActive);
            }
            else
            {
                cart = await _context.TbCarts
                    .Include(c => c.TbCartDetails)
                    .FirstOrDefaultAsync(c => c.SessionID == sessionId && c.IsActive);
            }

            if (cart == null)
            {
                cart = new TbCart
                {
                    UserID = userId,
                    SessionID = string.IsNullOrEmpty(userId) ? sessionId : null,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };

                _context.TbCarts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<bool> AddToCartAsync(string? userId, string sessionId, int productId, int detailProductId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId, sessionId);

                // Lấy thông tin DetailProduct
                var detailProduct = await _context.TbDetailProducts
                    .Include(d => d.Product)
                    .FirstOrDefaultAsync(d => d.Id == detailProductId && d.ProductID == productId);

                if (detailProduct == null)
                    return false;

                // Kiểm tra tồn kho
                if (detailProduct.Quantity < quantity)
                    return false;

                // Lấy giá cuối cùng
                var now = DateTime.Now;
                decimal price;

                // Kiểm tra có sale không
                if (detailProduct.SalePrice.HasValue && detailProduct.SalePrice < detailProduct.PriceAdjustment)
                {
                    bool isOnSale = true;

                    if (detailProduct.SaleStartDate.HasValue && now < detailProduct.SaleStartDate)
                        isOnSale = false;

                    if (detailProduct.SaleEndDate.HasValue && now > detailProduct.SaleEndDate)
                        isOnSale = false;

                    price = isOnSale ? detailProduct.SalePrice.Value : (detailProduct.PriceAdjustment ?? detailProduct.Product.Price);
                }
                else
                {
                    price = detailProduct.PriceAdjustment ?? detailProduct.Product.Price;
                }

                // Kiểm tra sản phẩm đã có trong giỏ chưa
                var existingItem = await _context.TbCartDetails
                    .FirstOrDefaultAsync(cd => cd.CartID == cart.CartID
                        && cd.ProductID == productId
                        && cd.DetailProductID == detailProductId);

                if (existingItem != null)
                {
                    // Kiểm tra tổng số lượng
                    if (existingItem.Quantity + quantity > detailProduct.Quantity)
                        return false;

                    existingItem.Quantity += quantity;
                    existingItem.Price = price;
                }
                else
                {
                    // Thêm mới
                    var cartDetail = new TbCartDetail
                    {
                        CartID = cart.CartID,
                        ProductID = productId,
                        DetailProductID = detailProductId,
                        Quantity = quantity,
                        Price = price,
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
                Console.WriteLine($"Error in AddToCartAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQuantityAsync(int cartDetailId, int quantity)
        {
            try
            {
                var cartDetail = await _context.TbCartDetails
                    .Include(cd => cd.DetailProduct)
                    .Include(cd => cd.Cart)
                    .FirstOrDefaultAsync(cd => cd.CartDetailID == cartDetailId);

                if (cartDetail == null)
                    return false;

                // Kiểm tra tồn kho
                if (cartDetail.DetailProduct != null && quantity > cartDetail.DetailProduct.Quantity)
                    return false;

                if (quantity <= 0)
                {
                    _context.TbCartDetails.Remove(cartDetail);
                }
                else
                {
                    cartDetail.Quantity = quantity;
                }

                if (cartDetail.Cart != null)
                {
                    cartDetail.Cart.ModifiedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateQuantityAsync: {ex.Message}");
                return false;
            }
        }

        // ✅ VALIDATION METHOD
        public async Task<(bool Success, string Message, int MaxQuantity)> ValidateCartItemAsync(int cartDetailId, int requestedQuantity)
        {
            var cartDetail = await _context.TbCartDetails
                .Include(cd => cd.DetailProduct)
                .FirstOrDefaultAsync(cd => cd.CartDetailID == cartDetailId);

            if (cartDetail == null)
                return (false, "Cart item not found", 0);

            if (cartDetail.DetailProduct == null)
                return (false, "Product variant not found", 0);

            var availableStock = cartDetail.DetailProduct.Quantity;

            if (requestedQuantity > availableStock)
                return (false, $"Only {availableStock} items available", availableStock);

            return (true, "OK", availableStock);
        }

        public async Task<bool> RemoveFromCartAsync(int cartDetailId)
        {
            try
            {
                var cartDetail = await _context.TbCartDetails
                    .Include(cd => cd.Cart)
                    .FirstOrDefaultAsync(cd => cd.CartDetailID == cartDetailId);

                if (cartDetail == null)
                    return false;

                _context.TbCartDetails.Remove(cartDetail);

                if (cartDetail.Cart != null)
                {
                    cartDetail.Cart.ModifiedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RemoveFromCartAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ClearCartAsync(string? userId, string sessionId)
        {
            try
            {
                var cart = await GetCartWithDetailsAsync(userId, sessionId);

                if (cart == null || !cart.TbCartDetails.Any())
                    return false;

                _context.TbCartDetails.RemoveRange(cart.TbCartDetails);
                cart.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ClearCartAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<TbCart?> GetCartWithDetailsAsync(string? userId, string sessionId)
        {
            try
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    return await _context.TbCarts
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.Product)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.Color)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.Size)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.ProductImages)
                        .FirstOrDefaultAsync(c => c.UserID == userId && c.IsActive);
                }
                else
                {
                    return await _context.TbCarts
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.Product)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.Color)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.Size)
                        .Include(c => c.TbCartDetails)
                            .ThenInclude(cd => cd.DetailProduct)
                                .ThenInclude(dp => dp!.ProductImages)
                        .FirstOrDefaultAsync(c => c.SessionID == sessionId && c.IsActive);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCartWithDetailsAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<int> GetCartItemCountAsync(string? userId, string sessionId)
        {
            try
            {
                var cart = await GetCartWithDetailsAsync(userId, sessionId);
                return cart?.TotalItems ?? 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}