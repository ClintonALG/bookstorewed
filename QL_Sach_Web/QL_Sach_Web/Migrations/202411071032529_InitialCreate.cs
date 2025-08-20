namespace QL_Sach_Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CT_HOADON",
                c => new
                    {
                        MaCTHD = c.String(nullable: false, maxLength: 10),
                        MaHD = c.String(maxLength: 10),
                        MaSach = c.String(maxLength: 10),
                        SoLuong = c.Int(nullable: false),
                        DonGia = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.MaCTHD)
                .ForeignKey("dbo.HOADONs", t => t.MaHD)
                .ForeignKey("dbo.SACHes", t => t.MaSach)
                .Index(t => t.MaHD)
                .Index(t => t.MaSach);
            
            CreateTable(
                "dbo.HOADONs",
                c => new
                    {
                        MaHD = c.String(nullable: false, maxLength: 10),
                        MaKhach = c.String(maxLength: 10),
                        MaNV = c.String(maxLength: 10),
                        NgayLap = c.DateTime(nullable: false),
                        TongTien = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.MaHD)
                .ForeignKey("dbo.KHACHHANGs", t => t.MaKhach)
                .ForeignKey("dbo.NHANVIENs", t => t.MaNV)
                .Index(t => t.MaKhach)
                .Index(t => t.MaNV);
            
            CreateTable(
                "dbo.KHACHHANGs",
                c => new
                    {
                        MaKhach = c.String(nullable: false, maxLength: 10),
                        HoVaTen = c.String(maxLength: 50),
                        DChi = c.String(maxLength: 50),
                        SDT = c.String(maxLength: 11),
                        Email = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.MaKhach);
            
            CreateTable(
                "dbo.TK_KHACHHANG",
                c => new
                    {
                        UserName = c.String(nullable: false, maxLength: 30),
                        MaKhach = c.String(nullable: false, maxLength: 10),
                    })
                .PrimaryKey(t => new { t.UserName, t.MaKhach })
                .ForeignKey("dbo.KHACHHANGs", t => t.MaKhach, cascadeDelete: true)
                .ForeignKey("dbo.TAIKHOANs", t => t.UserName, cascadeDelete: true)
                .Index(t => t.UserName)
                .Index(t => t.MaKhach);
            
            CreateTable(
                "dbo.TAIKHOANs",
                c => new
                    {
                        UserName = c.String(nullable: false, maxLength: 30),
                        PassWord = c.String(nullable: false, maxLength: 60),
                        RoleD = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.UserName);
            
            CreateTable(
                "dbo.TK_NHANVIEN",
                c => new
                    {
                        UserName = c.String(nullable: false, maxLength: 30),
                        MaNV = c.String(nullable: false, maxLength: 10),
                    })
                .PrimaryKey(t => new { t.UserName, t.MaNV })
                .ForeignKey("dbo.NHANVIENs", t => t.MaNV, cascadeDelete: true)
                .ForeignKey("dbo.TAIKHOANs", t => t.UserName, cascadeDelete: true)
                .Index(t => t.UserName)
                .Index(t => t.MaNV);
            
            CreateTable(
                "dbo.NHANVIENs",
                c => new
                    {
                        MaNV = c.String(nullable: false, maxLength: 10),
                        HoVaTen = c.String(maxLength: 50),
                        GTinh = c.String(maxLength: 3),
                        ChucVu = c.String(maxLength: 30),
                        Luong = c.Decimal(nullable: false, storeType: "money"),
                        DChi = c.String(maxLength: 50),
                        SDT = c.String(maxLength: 11),
                        Email = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.MaNV);
            
            CreateTable(
                "dbo.SACHes",
                c => new
                    {
                        MaSach = c.String(nullable: false, maxLength: 10),
                        TenSach = c.String(maxLength: 50),
                        MaTacGia = c.String(maxLength: 10),
                        MaNXB = c.String(maxLength: 10),
                        NamXB = c.Int(nullable: false),
                        MaTheLoai = c.String(maxLength: 10),
                        SoLuong = c.Int(nullable: false),
                        GiaBan = c.Decimal(nullable: false, storeType: "money"),
                        MoTa = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.MaSach)
                .ForeignKey("dbo.NXBs", t => t.MaNXB)
                .ForeignKey("dbo.TACGIAs", t => t.MaTacGia)
                .ForeignKey("dbo.THELOAIs", t => t.MaTheLoai)
                .Index(t => t.MaTacGia)
                .Index(t => t.MaNXB)
                .Index(t => t.MaTheLoai);
            
            CreateTable(
                "dbo.NXBs",
                c => new
                    {
                        MaNXB = c.String(nullable: false, maxLength: 10),
                        TenNXB = c.String(maxLength: 50),
                        DChi = c.String(maxLength: 50),
                        SDT = c.String(maxLength: 11),
                    })
                .PrimaryKey(t => t.MaNXB);
            
            CreateTable(
                "dbo.TACGIAs",
                c => new
                    {
                        MaTG = c.String(nullable: false, maxLength: 10),
                        TenTG = c.String(maxLength: 50),
                        QuocTich = c.String(maxLength: 20),
                        NgaySinh = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaTG);
            
            CreateTable(
                "dbo.THELOAIs",
                c => new
                    {
                        MaTL = c.String(nullable: false, maxLength: 10),
                        TenTL = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.MaTL);
            
            CreateTable(
                "dbo.CT_PHIEUNHAP",
                c => new
                    {
                        MaCTPN = c.String(nullable: false, maxLength: 10),
                        MaPN = c.String(maxLength: 10),
                        MaSach = c.String(maxLength: 10),
                        TenSach = c.String(maxLength: 50),
                        MaTacGia = c.String(maxLength: 10),
                        TenTG = c.String(maxLength: 50),
                        MaNXB = c.String(maxLength: 10),
                        TenNXB = c.String(maxLength: 50),
                        NamXB = c.Int(nullable: false),
                        MaTheLoai = c.String(maxLength: 10),
                        TenTL = c.String(maxLength: 20),
                        SoLuong = c.Int(nullable: false),
                        GiaBan = c.Decimal(nullable: false, storeType: "money"),
                        MoTa = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.MaCTPN)
                .ForeignKey("dbo.PHIEUNHAPs", t => t.MaPN)
                .Index(t => t.MaPN);
            
            CreateTable(
                "dbo.PHIEUNHAPs",
                c => new
                    {
                        MaPN = c.String(nullable: false, maxLength: 10),
                        MaNCC = c.String(maxLength: 10),
                        NgayLap = c.DateTime(nullable: false),
                        TongTien = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.MaPN)
                .ForeignKey("dbo.NHACUNGCAPs", t => t.MaNCC)
                .Index(t => t.MaNCC);
            
            CreateTable(
                "dbo.NHACUNGCAPs",
                c => new
                    {
                        MaNCC = c.String(nullable: false, maxLength: 10),
                        TenNCC = c.String(maxLength: 50),
                        DChi = c.String(maxLength: 100),
                        SDT = c.String(maxLength: 11),
                    })
                .PrimaryKey(t => t.MaNCC);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CT_PHIEUNHAP", "MaPN", "dbo.PHIEUNHAPs");
            DropForeignKey("dbo.PHIEUNHAPs", "MaNCC", "dbo.NHACUNGCAPs");
            DropForeignKey("dbo.CT_HOADON", "MaSach", "dbo.SACHes");
            DropForeignKey("dbo.SACHes", "MaTheLoai", "dbo.THELOAIs");
            DropForeignKey("dbo.SACHes", "MaTacGia", "dbo.TACGIAs");
            DropForeignKey("dbo.SACHes", "MaNXB", "dbo.NXBs");
            DropForeignKey("dbo.CT_HOADON", "MaHD", "dbo.HOADONs");
            DropForeignKey("dbo.HOADONs", "MaNV", "dbo.NHANVIENs");
            DropForeignKey("dbo.HOADONs", "MaKhach", "dbo.KHACHHANGs");
            DropForeignKey("dbo.TK_KHACHHANG", "UserName", "dbo.TAIKHOANs");
            DropForeignKey("dbo.TK_NHANVIEN", "UserName", "dbo.TAIKHOANs");
            DropForeignKey("dbo.TK_NHANVIEN", "MaNV", "dbo.NHANVIENs");
            DropForeignKey("dbo.TK_KHACHHANG", "MaKhach", "dbo.KHACHHANGs");
            DropIndex("dbo.PHIEUNHAPs", new[] { "MaNCC" });
            DropIndex("dbo.CT_PHIEUNHAP", new[] { "MaPN" });
            DropIndex("dbo.SACHes", new[] { "MaTheLoai" });
            DropIndex("dbo.SACHes", new[] { "MaNXB" });
            DropIndex("dbo.SACHes", new[] { "MaTacGia" });
            DropIndex("dbo.TK_NHANVIEN", new[] { "MaNV" });
            DropIndex("dbo.TK_NHANVIEN", new[] { "UserName" });
            DropIndex("dbo.TK_KHACHHANG", new[] { "MaKhach" });
            DropIndex("dbo.TK_KHACHHANG", new[] { "UserName" });
            DropIndex("dbo.HOADONs", new[] { "MaNV" });
            DropIndex("dbo.HOADONs", new[] { "MaKhach" });
            DropIndex("dbo.CT_HOADON", new[] { "MaSach" });
            DropIndex("dbo.CT_HOADON", new[] { "MaHD" });
            DropTable("dbo.NHACUNGCAPs");
            DropTable("dbo.PHIEUNHAPs");
            DropTable("dbo.CT_PHIEUNHAP");
            DropTable("dbo.THELOAIs");
            DropTable("dbo.TACGIAs");
            DropTable("dbo.NXBs");
            DropTable("dbo.SACHes");
            DropTable("dbo.NHANVIENs");
            DropTable("dbo.TK_NHANVIEN");
            DropTable("dbo.TAIKHOANs");
            DropTable("dbo.TK_KHACHHANG");
            DropTable("dbo.KHACHHANGs");
            DropTable("dbo.HOADONs");
            DropTable("dbo.CT_HOADON");
        }
    }
}
