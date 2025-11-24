using System;
using System.Collections.Generic;

namespace WebQuanLyBanQuanAo.Models.EF
{
    public partial class VwOrderSummary
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? ProductCount { get; set; }
    }
}
