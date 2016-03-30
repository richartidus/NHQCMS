namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedIsOptionalToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            AlterColumn("dbo.MeetingActionItem", "ReportAgendaItemId", c => c.Int());
            AlterColumn("dbo.MeetingActionItem", "AgendaItemId", c => c.Int());
            CreateIndex("dbo.MeetingActionItem", "ReportAgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "AgendaItemId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            AlterColumn("dbo.MeetingActionItem", "AgendaItemId", c => c.Int(nullable: false));
            AlterColumn("dbo.MeetingActionItem", "ReportAgendaItemId", c => c.Int(nullable: false));
            CreateIndex("dbo.MeetingActionItem", "AgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "ReportAgendaItemId");
        }
    }
}
