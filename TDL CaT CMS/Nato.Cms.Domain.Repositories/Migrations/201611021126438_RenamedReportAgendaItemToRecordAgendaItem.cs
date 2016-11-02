namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RenamedReportAgendaItemToRecordAgendaItem : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ReportAgendaItem", newName: "RecordAgendaItem");
            RenameColumn(table: "dbo.AgendaActionItem", name: "AgendaItem_Id", newName: "AgendaAgendaItem_Id");
            RenameColumn(table: "dbo.AgendaAction", name: "AgendaItem_Id", newName: "AgendaAgendaItem_Id");
            RenameColumn(table: "dbo.RecordAgendaItem", name: "ReportSectionHeaderId", newName: "RecordSectionHeader_Id");
            RenameColumn(table: "dbo.RecordAgendaItem", name: "AgendaItemId", newName: "AgendaItem_Id");
            RenameColumn(table: "dbo.RecordAction", name: "ReportAgendaItem_Id", newName: "RecordAgendaItem_Id");
            RenameColumn(table: "dbo.RecordActionItem", name: "ReportAgendaItem_Id", newName: "RecordAgendaItem_Id");
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_AgendaItemId", newName: "IX_AgendaItem_Id");
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_ReportSectionHeaderId", newName: "IX_RecordSectionHeader_Id");
            RenameIndex(table: "dbo.AgendaAction", name: "IX_AgendaItem_Id", newName: "IX_AgendaAgendaItem_Id");
            RenameIndex(table: "dbo.RecordAction", name: "IX_ReportAgendaItem_Id", newName: "IX_RecordAgendaItem_Id");
            RenameIndex(table: "dbo.AgendaActionItem", name: "IX_AgendaItem_Id", newName: "IX_AgendaAgendaItem_Id");
            RenameIndex(table: "dbo.RecordActionItem", name: "IX_ReportAgendaItem_Id", newName: "IX_RecordAgendaItem_Id");
        }

        public override void Down()
        {
            RenameIndex(table: "dbo.RecordActionItem", name: "IX_RecordAgendaItem_Id", newName: "IX_ReportAgendaItem_Id");
            RenameIndex(table: "dbo.AgendaActionItem", name: "IX_AgendaAgendaItem_Id", newName: "IX_AgendaItem_Id");
            RenameIndex(table: "dbo.RecordAction", name: "IX_RecordAgendaItem_Id", newName: "IX_ReportAgendaItem_Id");
            RenameIndex(table: "dbo.AgendaAction", name: "IX_AgendaAgendaItem_Id", newName: "IX_AgendaItem_Id");
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_RecordSectionHeader_Id", newName: "IX_ReportSectionHeaderId");
            RenameIndex(table: "dbo.RecordAgendaItem", name: "IX_AgendaItem_Id", newName: "IX_AgendaItemId");
            RenameColumn(table: "dbo.RecordActionItem", name: "RecordAgendaItem_Id", newName: "ReportAgendaItem_Id");
            RenameColumn(table: "dbo.RecordAction", name: "RecordAgendaItem_Id", newName: "ReportAgendaItem_Id");
            RenameColumn(table: "dbo.RecordAgendaItem", name: "AgendaItem_Id", newName: "AgendaItemId");
            RenameColumn(table: "dbo.RecordAgendaItem", name: "RecordSectionHeader_Id", newName: "ReportSectionHeaderId");
            RenameColumn(table: "dbo.AgendaAction", name: "AgendaAgendaItem_Id", newName: "AgendaItem_Id");
            RenameColumn(table: "dbo.AgendaActionItem", name: "AgendaAgendaItem_Id", newName: "AgendaItem_Id");
            RenameTable(name: "dbo.RecordAgendaItem", newName: "ReportAgendaItem");
        }
    }
}
