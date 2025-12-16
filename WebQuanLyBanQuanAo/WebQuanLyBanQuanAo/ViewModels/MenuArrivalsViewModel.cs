using System.Collections.Generic;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.ViewModel
{
    public class MenuArrivalsViewModel
    {
        public IEnumerable<TbProductCategory> Categories { get; set; } = new List<TbProductCategory>();
        public IEnumerable<ProductItemViewModel> Products { get; set; } = new List<ProductItemViewModel>();
    }
}