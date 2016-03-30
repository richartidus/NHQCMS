namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReportAgendaItemFKToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "ReportAgendaItemId", c => c.Int(nullable: false));
            CreateIndex("dbo.MeetingActionItem", "ReportAgendaItemId");
            AddForeignKey("dbo.MeetingActionItem", "ReportAgendaItemId", "dbo.ReportAgendaItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingActionItem", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            DropColumn("dbo.MeetingActionItem", "ReportAgendaItemId");
        }
    }
}
