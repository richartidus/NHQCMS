namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReplaceServiceWithStatus : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.User", "Service_Id", "dbo.Service");
            DropIndex("dbo.Service", "unique_Name");
            DropIndex("dbo.User", new[] { "Service_Id" });
            AddColumn("dbo.User", "Status", c => c.Int(nullable: false));
            AddColumn("dbo.User", "SubStatus", c => c.Int(nullable: false));
            DropColumn("dbo.User", "Service_Id");
            DropTable("dbo.Service");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Service",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 25),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.User", "Service_Id", c => c.Int());
            DropColumn("dbo.User", "SubStatus");
            DropColumn("dbo.User", "Status");
            CreateIndex("dbo.User", "Service_Id");
            CreateIndex("dbo.Service", "Name", unique: true, name: "unique_Name");
            AddForeignKey("dbo.User", "Service_Id", "dbo.Service", "Id");
        }
    }
}
