//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using WebQuanLyBanQuanAo.Data;
//using WebQuanLyBanQuanAo.Models.EF;
//using System;
//using System.Linq;

//namespace WebQuanLyBanQuanAo.Controllers
//{
//    public class CheckoutController : Controller
//    {
//        private readonly ApplicationDbContext _db;

//        public CheckoutController(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        // GET: /Checkout
//        public IActionResult Index()
//        {
//            var cart = GetCart();
//            if (cart == null)
//            {
//                TempData["Error"] = "Your cart is empty";
//                return RedirectToAction("Index", "Cart");
//            }

//            var cartDetails = _db.TbCartDetails
//                .Include(x => x.Product)
//                .Include(x => x.DetailProduct)
//                    .ThenInclude(d => d.Size)
//                .Include(x => x.DetailProduct)
//                    .ThenInclude(d => d.Color)
//                .Where(x => x.CartID == cart.CartID)
//                .ToList();

//            if (!cartDetails.Any())
//            {
//                TempData["Error"] = "Your cart is empty";
//                return RedirectToAction("Index", "Cart");
//            }

//            // Validate stock
//            foreach (var item in cartDetails)
//            {
//                if (item.DetailProduct.Quantity < item.Quantity)
//                {
//                    TempData["Error"] = $"Product '{item.Product.Title}' only has {item.DetailProduct.Quantity} items in stock";
//                    return RedirectToAction("Index", "Cart");
//                }
//            }

//            ViewBag.CartDetails = cartDetails;
//            ViewBag.TotalAmount = cartDetails.Sum(x => x.TotalPrice);
//            ViewBag.ShippingFee = 30000m; // Fixed shipping fee
//            ViewBag.FinalAmount = ViewBag.TotalAmount + ViewBag.ShippingFee;

//            return View();
//        }

//        // POST: /Checkout/PlaceOrder
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult PlaceOrder(
//            string customerName,
//            string customerPhone,
//            string customerEmail,
//            string shippingAddress,
//            string ward,
//            string district,
//            string province,
//            string paymentMethod,
//            string note)
//        {
//            try
//            {
//                // Validate input
//                if (string.IsNullOrWhiteSpace(customerName) ||
//                    string.IsNullOrWhiteSpace(customerPhone) ||
//                    string.IsNullOrWhiteSpace(customerEmail) ||
//                    string.IsNullOrWhiteSpace(shippingAddress) ||
//                    string.IsNullOrWhiteSpace(district) ||
//                    string.IsNullOrWhiteSpace(province))
//                {
//                    TempData["Error"] = "Please fill in all required fields";
//                    return RedirectToAction("Index");
//                }

//                var cart = GetCart();
//                if (cart == null)
//                {
//                    TempData["Error"] = "Your cart is empty";
//                    return RedirectToAction("Index", "Cart");
//                }

//                var cartDetails = _db.TbCartDetails
//                    .Include(x => x.Product)
//                    .Include(x => x.DetailProduct)
//                        .ThenInclude(d => d.Size)
//                    .Include(x => x.DetailProduct)
//                        .ThenInclude(d => d.Color)
//                    .Where(x => x.CartID == cart.CartID)
//                    .ToList();

//                if (!cartDetails.Any())
//                {
//                    TempData["Error"] = "Your cart is empty";
//                    return RedirectToAction("Index", "Cart");
//                }

//                // Create Order
//                var order = new TbOrder
//                {
//                    CustomerName = customerName.Trim(),
//                    CustomerPhone = customerPhone.Trim(),
//                    CustomerEmail = customerEmail.Trim(),
//                    ShippingAddress = shippingAddress.Trim(),
//                    Ward = ward?.Trim(),
//                    District = district.Trim(),
//                    Province = province.Trim(),
//                    Note = note?.Trim(),
//                    PaymentMethod = paymentMethod,
//                    PaymentStatus = paymentMethod == "COD" ? "Pending" : "Pending",
//                    OrderStatus = "Pending",
//                    TotalAmount = cartDetails.Sum(x => x.TotalPrice),
//                    ShippingFee = 30000m,
//                    Discount = 0,
//                    OrderDate = DateTime.Now
//                };

//                order.FinalAmount = order.TotalAmount + order.ShippingFee - order.Discount;

//                _db.TbOrders.Add(order);
//                _db.SaveChanges();

//                // Create Order Details & Update Stock
//                foreach (var item in cartDetails)
//                {
//                    // Check stock again
//                    var variant = _db.TbDetailProducts.Find(item.DetailProductID);
//                    if (variant.Quantity < item.Quantity)
//                    {
//                        _db.TbOrders.Remove(order);
//                        _db.SaveChanges();
//                        TempData["Error"] = $"Product '{item.Product.Title}' is out of stock";
//                        return RedirectToAction("Index", "Cart");
//                    }

//                    var orderDetail = new TbOrderDetail
//                    {
//                        OrderID = order.OrderID,
//                        ProductID = item.ProductID,
//                        DetailProductID = item.DetailProductID,
//                        ProductName = item.Product.Title,
//                        SizeName = item.DetailProduct.Size?.SizeName,
//                        ColorName = item.DetailProduct.Color?.ColorName,
//                        ProductImage = item.DetailProduct.MainImage ?? item.Product.Image,
//                        Quantity = item.Quantity,
//                        Price = item.Price,
//                        Discount = 0
//                    };

//                    _db.TbOrderDetails.Add(orderDetail);

//                    // Update stock
//                    variant.Quantity -= item.Quantity;
//                }

//                // Clear cart
//                _db.TbCartDetails.RemoveRange(cartDetails);
//                _db.SaveChanges();

//                TempData["Success"] = "Order placed successfully!";
//                return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = "An error occurred: " + ex.Message;
//                return RedirectToAction("Index");
//            }
//        }

//        // GET: /Checkout/OrderSuccess
//        public IActionResult OrderSuccess(string orderCode)
//        {
//            var order = _db.TbOrders
//                .Include(x => x.TbOrderDetails)
//                .FirstOrDefault(x => x.OrderCode == orderCode);

//            if (order == null)
//            {
//                return NotFound();
//            }

//            return View(order);
//        }

//        // GET: /Checkout/OrderTracking
//        public IActionResult OrderTracking(string orderCode)
//        {
//            if (string.IsNullOrWhiteSpace(orderCode))
//            {
//                return View();
//            }

//            var order = _db.TbOrders
//                .Include(x => x.TbOrderDetails)
//                    .ThenInclude(d => d.Product)
//                .FirstOrDefault(x => x.OrderCode == orderCode);

//            if (order == null)
//            {
//                TempData["Error"] = "Order not found";
//            }

//            return View(order);
//        }

//        private TbCart GetCart()
//        {
//            string sessionId = HttpContext.Session.GetString("CartSessionID");
//            if (string.IsNullOrEmpty(sessionId)) return null;

//            return _db.TbCarts
//                .Include(x => x.TbCartDetails)
//                .FirstOrDefault(x => x.SessionID == sessionId && x.IsActive);
//        }
//    }
//}