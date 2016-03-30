namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangedMeetingActionItemToAgendaItemFKinReportAgendaItem : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReportAgendaItem", "agendaActionItemId", "dbo.MeetingActionItem");
            DropIndex("dbo.ReportAgendaItem", new[] { "agendaActionItemId" });
            AddColumn("dbo.ReportAgendaItem", "AgendaItemId", c => c.Int());
            CreateIndex("dbo.ReportAgendaItem", "AgendaItemId");
            AddForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaItem", "Id");
            DropColumn("dbo.ReportAgendaItem", "agendaActionItemId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ReportAgendaItem", "agendaActionItemId", c => c.Int());
            DropForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaItem");
            DropIndex("dbo.ReportAgendaItem", new[] { "AgendaItemId" });
            DropColumn("dbo.ReportAgendaItem", "AgendaItemId");
            CreateIndex("dbo.ReportAgendaItem", "agendaActionItemId");
            AddForeignKey("dbo.ReportAgendaItem", "agendaActionItemId", "dbo.MeetingActionItem", "Id");
        }
    }
}
