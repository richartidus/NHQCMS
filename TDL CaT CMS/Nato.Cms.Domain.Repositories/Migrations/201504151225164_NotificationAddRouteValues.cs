namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NotificationAddRouteValues : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Notification", "RouteValues", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Notification", "RouteValues");
        }
    }
}
