namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOpenClosedToActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "OpenClosed", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MeetingActionItem", "OpenClosed");
        }
    }
}
