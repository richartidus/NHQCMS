namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMeetingRaisedAtToAgendaElements : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BaseActionItem", "MeetingRaisedAt_Id", c => c.Int());
            AddColumn("dbo.BaseAction", "MeetingRaisedAt_Id", c => c.Int());
            AddColumn("dbo.BaseReference", "MeetingRaisedAt_Id", c => c.Int());
            CreateIndex("dbo.BaseActionItem", "MeetingRaisedAt_Id");
            CreateIndex("dbo.BaseAction", "MeetingRaisedAt_Id");
            CreateIndex("dbo.BaseReference", "MeetingRaisedAt_Id");
            AddForeignKey("dbo.BaseActionItem", "MeetingRaisedAt_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.BaseAction", "MeetingRaisedAt_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.BaseReference", "MeetingRaisedAt_Id", "dbo.Meeting", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BaseReference", "MeetingRaisedAt_Id", "dbo.Meeting");
            DropForeignKey("dbo.BaseAction", "MeetingRaisedAt_Id", "dbo.Meeting");
            DropForeignKey("dbo.BaseActionItem", "MeetingRaisedAt_Id", "dbo.Meeting");
            DropIndex("dbo.BaseReference", new[] { "MeetingRaisedAt_Id" });
            DropIndex("dbo.BaseAction", new[] { "MeetingRaisedAt_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "MeetingRaisedAt_Id" });
            DropColumn("dbo.BaseReference", "MeetingRaisedAt_Id");
            DropColumn("dbo.BaseAction", "MeetingRaisedAt_Id");
            DropColumn("dbo.BaseActionItem", "MeetingRaisedAt_Id");
        }
    }
}
