namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSeperateEmailNotificationToggles : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "RecieveEmailActionNotifications", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "RecieveEmailInformationNotifications", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "RecieveEmailNotifications");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Account", "RecieveEmailNotifications", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "RecieveEmailInformationNotifications");
            DropColumn("dbo.Account", "RecieveEmailActionNotifications");
        }
    }
}
