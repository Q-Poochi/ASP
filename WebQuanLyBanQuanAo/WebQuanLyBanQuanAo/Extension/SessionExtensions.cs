using Microsoft.AspNetCore.Http;
using Newtonsoft.Json; // Cần thư viện Newtonsoft.Json

namespace WebQuanLyBanQuanAo.Extensions
{
    public static class SessionExtensions
    {
        // Hàm lưu object vào Session
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        // Hàm lấy object từ Session (Đây là hàm bạn đang thiếu)
        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonConvert.DeserializeObject<T>(value);
        }
    }
}