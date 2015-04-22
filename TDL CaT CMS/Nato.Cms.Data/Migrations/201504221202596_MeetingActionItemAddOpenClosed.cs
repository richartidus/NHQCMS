namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MeetingActionItemAddOpenClosed : DbMigration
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
