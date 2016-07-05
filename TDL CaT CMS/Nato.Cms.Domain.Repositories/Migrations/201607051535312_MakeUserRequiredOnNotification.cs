namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeUserRequiredOnNotification : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Notification", "User_Id", "dbo.User");
            DropIndex("dbo.Notification", new[] { "User_Id" });
            AlterColumn("dbo.Notification", "User_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.Notification", "User_Id");
            AddForeignKey("dbo.Notification", "User_Id", "dbo.User", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Notification", "User_Id", "dbo.User");
            DropIndex("dbo.Notification", new[] { "User_Id" });
            AlterColumn("dbo.Notification", "User_Id", c => c.Int());
            CreateIndex("dbo.Notification", "User_Id");
            AddForeignKey("dbo.Notification", "User_Id", "dbo.User", "Id");
        }
    }
}
