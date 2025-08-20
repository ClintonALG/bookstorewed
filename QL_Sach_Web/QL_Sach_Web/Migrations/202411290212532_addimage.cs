namespace QL_Sach_Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addimage : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SACHes", "image", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.SACHes", "image");
        }
    }
}
