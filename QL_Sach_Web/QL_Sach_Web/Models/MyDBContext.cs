using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Spatial;
using System.Linq;
using System.Web;

namespace QL_Sach_Web.Models
{
    public class MyDBContext : DbContext
    {
        public MyDBContext() : base("name=MyCSDL")
        {
        }

        public DbSet<NHANVIEN> NHANVIEN { get; set; }
        public DbSet<TACGIA> TACGIA { get; set; }
        public DbSet<NXB> NXB { get; set; }
        public DbSet<THELOAI> THELOAI { get; set; }
        public DbSet<SACH> SACH { get; set; }
        public DbSet<KHACHHANG> KHACHHANG { get; set; }
        public DbSet<HOADON> HOADON { get; set; }
        public DbSet<CT_HOADON> CT_HOADON { get; set; }
        public DbSet<NHACUNGCAP> NHACUNGCAP { get; set; }
        public DbSet<PHIEUNHAP> PHIEUNHAP{ get; set; }
        public DbSet<CT_PHIEUNHAP> CT_PHIEUNHAP { get; set; }
        public DbSet<TAIKHOAN> TAIKHOAN { get; set; }
        public DbSet<TK_KHACHHANG> TK_KHACHHANG { get; set; }
        public DbSet<TK_NHANVIEN> TK_NHANVIEN { get; set; }
        public DbSet<GioHang> GIOHANG { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
