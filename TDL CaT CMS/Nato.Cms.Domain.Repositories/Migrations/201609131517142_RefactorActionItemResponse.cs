namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RefactorActionItemResponse : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.RecordActionItemResponse", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.Report", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report");
            RenameTable(name: "dbo.RecordActionItemResponse", newName: "ActionItemResponse");
            DropIndex("dbo.Report", new[] { "MeetingId" });
            DropPrimaryKey("dbo.Report");
            DropColumn("dbo.Report", "Id");
            RenameColumn(table: "dbo.ActionItemResponse", name: "RecordActionItem_Id", newName: "ActionItem_Id");
            RenameColumn(table: "dbo.Report", name: "MeetingId", newName: "Id");
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_RecordActionItem_Id", newName: "IX_ActionItem_Id");
            AlterColumn("dbo.Report", "Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.Report", "Id");
            CreateIndex("dbo.Report", "Id");
            AddForeignKey("dbo.ActionItemResponse", "ActionItem_Id", "dbo.BaseActionItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Report", "Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report", "Id", cascadeDelete: true);
        }

        public override void Down()
        {
            DropForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report");
            DropForeignKey("dbo.Report", "Id", "dbo.Meeting");
            DropForeignKey("dbo.ActionItemResponse", "ActionItem_Id", "dbo.BaseActionItem");
            DropIndex("dbo.Report", new[] { "Id" });
            DropPrimaryKey("dbo.Report");
            AlterColumn("dbo.Report", "Id", c => c.Int(nullable: false, identity: true));
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_ActionItem_Id", newName: "IX_RecordActionItem_Id");
            RenameColumn(table: "dbo.Report", name: "Id", newName: "MeetingId");
            RenameColumn(table: "dbo.ActionItemResponse", name: "ActionItem_Id", newName: "RecordActionItem_Id");
            AddColumn("dbo.Report", "Id", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Report", "Id");
            CreateIndex("dbo.Report", "MeetingId");
            RenameTable(name: "dbo.ActionItemResponse", newName: "RecordActionItemResponse");
            AddForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Report", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RecordActionItemResponse", "RecordActionItem_Id", "dbo.RecordActionItem", "Id");
        }
    }
}
