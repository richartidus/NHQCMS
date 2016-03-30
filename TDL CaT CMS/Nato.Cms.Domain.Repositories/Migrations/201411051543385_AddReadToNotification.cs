namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReadToNotification : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Notification", "Read", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Notification", "Read");
        }
    }
}
