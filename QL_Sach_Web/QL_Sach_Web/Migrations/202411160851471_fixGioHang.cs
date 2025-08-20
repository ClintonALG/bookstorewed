namespace QL_Sach_Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fixGioHang : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GioHangs",
                c => new
                    {
                        MaGH = c.String(nullable: false, maxLength: 10),
                        MaSach = c.String(maxLength: 10),
                        DonGia = c.Double(nullable: false),
                        SoLuong = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MaGH)
                .ForeignKey("dbo.SACHes", t => t.MaSach)
                .Index(t => t.MaSach);
            
            AddColumn("dbo.SACHes", "GioHang_MaGH", c => c.String(maxLength: 10));
            AlterColumn("dbo.SACHes", "GiaBan", c => c.Double(nullable: false));
            CreateIndex("dbo.SACHes", "GioHang_MaGH");
            AddForeignKey("dbo.SACHes", "GioHang_MaGH", "dbo.GioHangs", "MaGH");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SACHes", "GioHang_MaGH", "dbo.GioHangs");
            DropForeignKey("dbo.GioHangs", "MaSach", "dbo.SACHes");
            DropIndex("dbo.GioHangs", new[] { "MaSach" });
            DropIndex("dbo.SACHes", new[] { "GioHang_MaGH" });
            AlterColumn("dbo.SACHes", "GiaBan", c => c.Decimal(nullable: false, storeType: "money"));
            DropColumn("dbo.SACHes", "GioHang_MaGH");
            DropTable("dbo.GioHangs");
        }
    }
}
