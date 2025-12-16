using System;

namespace WebQuanLyBanQuanAo.ViewModel
{
    public class ProductItemViewModel
    {
        // Basic Info
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Alias { get; set; }
        public string? Image { get; set; }
        public string? MainImage { get; set; }

        // Pricing
        public decimal Price { get; set; }
        public decimal? PriceSale { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal OriginalPrice { get; set; }

        // Sale Info
        public bool IsSale { get; set; }
        public bool HasActiveSale { get; set; }
        public int MaxDiscountPercent { get; set; }

        // Status
        public bool IsFeature { get; set; }
        public bool IsHome { get; set; }
        public int TotalQuantity { get; set; }

        // Category
        public string CategoryAlias { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        // Dates
        public DateTime? CreateDate { get; set; }

        // Computed Properties
        public decimal GetSaveAmount()
        {
            if (HasActiveSale && OriginalPrice > MinPrice)
            {
                return OriginalPrice - MinPrice;
            }
            return 0;
        }

        public bool IsNew()
        {
            if (CreateDate.HasValue)
            {
                var daysSinceCreated = (DateTime.Now - CreateDate.Value).TotalDays;
                return daysSinceCreated <= 30; // Sản phẩm mới trong 30 ngày
            }
            return false;
        }

        public string GetImageUrl()
        {
            // Ưu tiên: MainImage > Image > Default
            if (!string.IsNullOrEmpty(MainImage))
                return MainImage;

            if (!string.IsNullOrEmpty(Image))
                return Image;

            return "/images/no-image.png";
        }

        public string GetPriceDisplay()
        {
            if (HasActiveSale)
            {
                return $"{MinPrice:N0}đ";
            }

            if (MinPrice != MaxPrice)
            {
                return $"{MinPrice:N0}đ - {MaxPrice:N0}đ";
            }

            return $"{MinPrice:N0}đ";
        }

        public string GetDiscountPercentDisplay()
        {
            if (HasActiveSale && OriginalPrice > 0)
            {
                var percent = Math.Round(GetSaveAmount() / OriginalPrice * 100);
                return $"-{percent}%";
            }
            return string.Empty;
        }
    }
}