using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    
    public partial class WebQuanLyBanHangContext : DbContext
    {
        public WebQuanLyBanHangContext(DbContextOptions<WebQuanLyBanHangContext> options)
            : base(options)
        {
        }

       
        public DbSet<TbCategory>? TbCategories { get; set; }
        public DbSet<TbNews>? TbNews { get; set; }
        public DbSet<TbPost>? TbPosts { get; set; }

        public DbSet<TbProduct>? TbProducts { get; set; }
        public DbSet<TbProductImage>? TbProductImages { get; set; }
        public DbSet<TbProductCategory>? TbProductCategories { get; set; }

        public DbSet<TbOrder>? TbOrders { get; set; }
        public DbSet<TbOrderDetail>? TbOrderDetails { get; set; }

        public DbSet<TbContact>? TbContacts { get; set; }
        public DbSet<TbQuangCao>? TbQuangCaos { get; set; }
        public DbSet<TbSubcribe>? TbSubcribes { get; set; }
        public DbSet<TbSystemSetting>? TbSystemSettings { get; set; }

        public DbSet<VwOrderSummary>? VwOrderSummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         
        }
    }
}
