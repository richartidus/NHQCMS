namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedFKToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportAgendaItem", "agendaActionItemId", c => c.Int());
            CreateIndex("dbo.ReportAgendaItem", "agendaActionItemId");
            AddForeignKey("dbo.ReportAgendaItem", "agendaActionItemId", "dbo.MeetingActionItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ReportAgendaItem", "agendaActionItemId", "dbo.MeetingActionItem");
            DropIndex("dbo.ReportAgendaItem", new[] { "agendaActionItemId" });
            DropColumn("dbo.ReportAgendaItem", "agendaActionItemId");
        }
    }
}
