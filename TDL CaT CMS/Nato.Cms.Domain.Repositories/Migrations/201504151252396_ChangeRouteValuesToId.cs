namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeRouteValuesToId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Notification", "ActionId", c => c.Int());
            DropColumn("dbo.Notification", "RouteValues");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Notification", "RouteValues", c => c.String());
            DropColumn("dbo.Notification", "ActionId");
        }
    }
}
