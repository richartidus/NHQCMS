namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RenamedReportAgendaItemToRecordAgendaItem : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ReportAgendaItem", newName: "RecordAgendaItem");
            DropForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaAgendaItem");
            DropIndex("dbo.RecordAgendaItem", new[] { "AgendaItemId" });
            RenameColumn(table: "dbo.RecordAgendaItem", name: "ReportSectionHeaderId", newName: "RecordSectionHeader_Id");
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_ReportSectionHeaderId", newName: "IX_RecordSectionHeader_Id");
            DropColumn("dbo.RecordAgendaItem", "AgendaItemId");
        }

        public override void Down()
        {
            AddColumn("dbo.RecordAgendaItem", "AgendaItemId", c => c.Int());
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_RecordSectionHeader_Id", newName: "IX_ReportSectionHeaderId");
            RenameColumn(table: "dbo.RecordAgendaItem", name: "RecordSectionHeader_Id", newName: "ReportSectionHeaderId");
            CreateIndex("dbo.RecordAgendaItem", "AgendaItemId");
            AddForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaAgendaItem", "Id");
            RenameTable(name: "dbo.RecordAgendaItem", newName: "ReportAgendaItem");
        }
    }
}
