namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class FixedEmailReceivedSpelling : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "ReceiveEmailActionNotifications", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "ReceiveEmailInformationNotifications", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "RecieveEmailActionNotifications");
            DropColumn("dbo.Account", "RecieveEmailInformationNotifications");
        }

        public override void Down()
        {
            AddColumn("dbo.Account", "RecieveEmailInformationNotifications", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "RecieveEmailActionNotifications", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "ReceiveEmailInformationNotifications");
            DropColumn("dbo.Account", "ReceiveEmailActionNotifications");
        }
    }
}
