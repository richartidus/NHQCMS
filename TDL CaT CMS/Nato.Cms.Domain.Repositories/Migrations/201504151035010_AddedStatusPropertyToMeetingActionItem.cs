namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedStatusPropertyToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "Status", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.MeetingActionItem", "Status");
        }
    }
}
