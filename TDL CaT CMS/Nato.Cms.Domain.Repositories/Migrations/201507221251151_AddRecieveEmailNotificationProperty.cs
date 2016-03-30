namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRecieveEmailNotificationProperty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "RecieveEmailNotifications", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Account", "RecieveEmailNotifications");
        }
    }
}
