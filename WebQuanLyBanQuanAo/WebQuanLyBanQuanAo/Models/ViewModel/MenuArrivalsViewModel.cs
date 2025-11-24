using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Models.ViewModels
{
    // ViewModel chính
    public class MenuArrivalsViewModel
    {
        public List<TbProductCategory> Categories { get; set; } = new List<TbProductCategory>();
        public List<ProductItemViewModel> Products { get; set; } = new List<ProductItemViewModel>();
    }

    // ViewModel cho từng sản phẩm
    public class ProductItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Alias { get; set; }
        public string? Image { get; set; }
        public string? MainImage { get; set; }
        public decimal Price { get; set; }
        public decimal? PriceSale { get; set; }
        public bool IsSale { get; set; }
        public bool IsFeature { get; set; }
        public bool IsHome { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CategoryAlias { get; set; }
        public string CategoryName { get; set; }

        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal OriginalPrice { get; set; }
        public bool HasActiveSale { get; set; }
        public int TotalQuantity { get; set; }
        public int MaxDiscountPercent { get; set; }

        // Helper methods
        public bool IsNew()
        {
            if (!CreateDate.HasValue) return false;
            return (DateTime.Now - CreateDate.Value).TotalDays <= 7;
        }

        public decimal GetSaveAmount()
        {
            if (HasActiveSale && OriginalPrice > MinPrice)
            {
                return OriginalPrice - MinPrice;
            }
            return 0;
        }

        public string GetImageUrl()
        {
            return !string.IsNullOrEmpty(MainImage) ? MainImage :
                   !string.IsNullOrEmpty(Image) ? Image :
                   "/images/no-image.png";
        }
    }
}