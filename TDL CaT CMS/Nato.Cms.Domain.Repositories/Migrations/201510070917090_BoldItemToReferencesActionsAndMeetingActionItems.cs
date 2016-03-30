namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BoldItemToReferencesActionsAndMeetingActionItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Action", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.References", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.ReportAction", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.ReportReference", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", c => c.Int());
            CreateIndex("dbo.Action", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.References", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.ReportAction", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.ReportReference", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.MeetingActionItem", "IntroducedAtMeeting_Id");
            AddForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.References", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.ReportReference", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportReference", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.References", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropIndex("dbo.MeetingActionItem", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ReportReference", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ReportAction", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.References", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.Action", new[] { "IntroducedAtMeeting_Id" });
            DropColumn("dbo.MeetingActionItem", "IntroducedAtMeeting_Id");
            DropColumn("dbo.ReportReference", "IntroducedAtMeeting_Id");
            DropColumn("dbo.ReportAction", "IntroducedAtMeeting_Id");
            DropColumn("dbo.References", "IntroducedAtMeeting_Id");
            DropColumn("dbo.Action", "IntroducedAtMeeting_Id");
        }
    }
}
