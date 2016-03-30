namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeSupportStaffRequired : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Group", new[] { "SupportStaffId" });
            AlterColumn("dbo.Group", "SupportStaffId", c => c.Int(nullable: false));
            CreateIndex("dbo.Group", "SupportStaffId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Group", new[] { "SupportStaffId" });
            AlterColumn("dbo.Group", "SupportStaffId", c => c.Int());
            CreateIndex("dbo.Group", "SupportStaffId");
        }
    }
}
