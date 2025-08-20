namespace QL_Sach_Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fixGioHang2 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.GioHangs", "MaSach", "dbo.SACHes");
            DropForeignKey("dbo.SACHes", "GioHang_MaGH", "dbo.GioHangs");
            DropIndex("dbo.SACHes", new[] { "GioHang_MaGH" });
            DropIndex("dbo.GioHangs", new[] { "MaSach" });
            DropPrimaryKey("dbo.GioHangs");
            AddColumn("dbo.SACHes", "GioHang_MaSach", c => c.String(maxLength: 10));
            AlterColumn("dbo.GioHangs", "MaSach", c => c.String(nullable: false, maxLength: 10));
            AddPrimaryKey("dbo.GioHangs", new[] { "MaGH", "MaSach" });
            CreateIndex("dbo.SACHes", new[] { "GioHang_MaGH", "GioHang_MaSach" });
            CreateIndex("dbo.GioHangs", "MaSach");
            AddForeignKey("dbo.GioHangs", "MaSach", "dbo.SACHes", "MaSach", cascadeDelete: true);
            AddForeignKey("dbo.SACHes", new[] { "GioHang_MaGH", "GioHang_MaSach" }, "dbo.GioHangs", new[] { "MaGH", "MaSach" });
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SACHes", new[] { "GioHang_MaGH", "GioHang_MaSach" }, "dbo.GioHangs");
            DropForeignKey("dbo.GioHangs", "MaSach", "dbo.SACHes");
            DropIndex("dbo.GioHangs", new[] { "MaSach" });
            DropIndex("dbo.SACHes", new[] { "GioHang_MaGH", "GioHang_MaSach" });
            DropPrimaryKey("dbo.GioHangs");
            AlterColumn("dbo.GioHangs", "MaSach", c => c.String(maxLength: 10));
            DropColumn("dbo.SACHes", "GioHang_MaSach");
            AddPrimaryKey("dbo.GioHangs", "MaGH");
            CreateIndex("dbo.GioHangs", "MaSach");
            CreateIndex("dbo.SACHes", "GioHang_MaGH");
            AddForeignKey("dbo.SACHes", "GioHang_MaGH", "dbo.GioHangs", "MaGH");
            AddForeignKey("dbo.GioHangs", "MaSach", "dbo.SACHes", "MaSach");
        }
    }
}
