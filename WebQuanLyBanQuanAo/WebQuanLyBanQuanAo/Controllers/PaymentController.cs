using Microsoft.AspNetCore.Mvc;
using WebQuanLyBanQuanAo.Services; // Nhớ using namespace chứa VnPayLibrary
using WebQuanLyBanQuanAo.Models.EF; // namespace chứa Order Model của bạn

namespace WebQuanLyBanQuanAo.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IConfiguration _configuration;

        public PaymentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Action này được gọi khi user bấm "Thanh toán VNPay"
        public IActionResult CreatePaymentUrl(double amount) // Nhận số tiền từ giỏ hàng
        {
            var vnPayModel = new VnPayLibrary();
            var timeNow = DateTime.Now;
            var tick = DateTime.Now.Ticks.ToString();

            // Lấy thông tin từ cấu hình
            string vnp_ReturnUrl = _configuration["VnPay:ReturnUrl"];
            string vnp_Url = _configuration["VnPay:BaseUrl"];
            string vnp_TmnCode = _configuration["VnPay:TmnCode"];
            string vnp_HashSecret = _configuration["VnPay:HashSecret"];

            // Tạo dữ liệu gửi sang VNPay
            vnPayModel.AddRequestData("vnp_Version", _configuration["VnPay:Version"]);
            vnPayModel.AddRequestData("vnp_Command", _configuration["VnPay:Command"]);
            vnPayModel.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnPayModel.AddRequestData("vnp_Amount", ((long)(amount * 100)).ToString()); // Số tiền nhân 100
            vnPayModel.AddRequestData("vnp_CreateDate", timeNow.ToString("yyyyMMddHHmmss"));
            vnPayModel.AddRequestData("vnp_CurrCode", _configuration["VnPay:CurrCode"]);
            vnPayModel.AddRequestData("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
            vnPayModel.AddRequestData("vnp_Locale", _configuration["VnPay:Locale"]);

            // Thông tin đơn hàng
            vnPayModel.AddRequestData("vnp_OrderInfo", "Thanh toan don hang:" + tick);
            vnPayModel.AddRequestData("vnp_OrderType", "other"); // Loại hàng hóa
            vnPayModel.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);

            // Mã đơn hàng (phải là duy nhất) - Ở đây dùng tick làm ví dụ, thực tế nên dùng Id đơn hàng
            vnPayModel.AddRequestData("vnp_TxnRef", tick);

            // Tạo URL thanh toán
            string paymentUrl = vnPayModel.CreateRequestUrl(vnp_Url, vnp_HashSecret);

            return Redirect(paymentUrl);
        }

        // Action này nhận kết quả trả về từ VNPay
        [HttpGet]
        [Route("Callback")]
        public IActionResult PaymentCallback()
        {
            var response = Request.Query;
            if (response.Count == 0)
            {
                return RedirectToAction("Index", "Home"); // Không có dữ liệu thì về trang chủ
            }

            var vnPayLibrary = new VnPayLibrary();
            foreach (var (key, value) in response)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnPayLibrary.AddResponseData(key, value.ToString());
                }
            }

            // Lấy mã hash từ VNPay trả về
            string vnp_SecureHash = vnPayLibrary.GetResponseData("vnp_SecureHash");
            string vnp_HashSecret = _configuration["VnPay:HashSecret"];

            // Kiểm tra chữ ký (Quan trọng: Tránh hacker giả mạo)
            bool checkSignature = vnPayLibrary.ValidateSignature(vnp_SecureHash, vnp_HashSecret);
            string vnp_ResponseCode = vnPayLibrary.GetResponseData("vnp_ResponseCode");

            // Lấy thông tin đơn hàng để cập nhật vào DB
            string orderId = vnPayLibrary.GetResponseData("vnp_TxnRef");
            string amount = vnPayLibrary.GetResponseData("vnp_Amount");

            if (checkSignature)
            {
                if (vnp_ResponseCode == "00")
                {
                    // Thanh toán thành công
                    // TODO: Cập nhật trạng thái đơn hàng trong Database thành "Đã thanh toán"
                    // var order = _context.Orders.Find(orderId);
                    // order.Status = 2; // Đã thanh toán
                    // _context.SaveChanges();

                    ViewBag.Message = "Giao dịch thành công!";
                    ViewBag.Amount = amount;
                }
                else
                {
                    // Thanh toán thất bại (Khách hủy, hết tiền, lỗi...)
                    ViewBag.Message = $"Lỗi thanh toán. Mã lỗi: {vnp_ResponseCode}";
                }
            }
            else
            {
                ViewBag.Message = "Có lỗi xảy ra trong quá trình xử lý (Sai chữ ký)";
            }

            return View();
        }
    }
}