namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addMeetingIdToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "MeetingId", c => c.Int(nullable: false));
            CreateIndex("dbo.MeetingActionItem", "MeetingId");
            AddForeignKey("dbo.MeetingActionItem", "MeetingId", "dbo.Meeting", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingActionItem", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.MeetingActionItem", new[] { "MeetingId" });
            DropColumn("dbo.MeetingActionItem", "MeetingId");
        }
    }
}
