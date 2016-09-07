namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RefactorActionItems : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.MeetingActionItem", "ActionItemId", "dbo.ActionItem");
            DropForeignKey("dbo.MeetingActionItem", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ActionItemNations", "NationId", "dbo.DocumentOwner");
            DropForeignKey("dbo.ActionItemNations", "MeetingActionItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.MeetingActionItem", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.MeetingActionItem", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ActionItemResponse", "MeetingActionItemId", "dbo.MeetingActionItem");
            RenameTable(name: "dbo.ActionItemResponse", newName: "RecordActionItemResponse");
            DropIndex("dbo.MeetingActionItem", new[] { "ActionItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "MeetingId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ActionItem", new[] { "MeetingId" });
            DropIndex("dbo.ActionItemNations", new[] { "MeetingActionItemId" });
            DropIndex("dbo.ActionItemNations", new[] { "NationId" });
            DropIndex("dbo.RecordActionItemResponse", new[] { "MeetingActionItemId" });
            CreateTable(
                "dbo.BaseActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Number = c.Int(nullable: false),
                        Action = c.String(nullable: false),
                        Deadline = c.DateTimeOffset(nullable: false, precision: 0),
                        SilentProcedure = c.Boolean(nullable: false),
                        IncludeAllActionees = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        MeetingRaisedAt_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingRaisedAt_Id)
                .Index(t => t.MeetingRaisedAt_Id);

            CreateTable(
                "dbo.BaseActionItemDocumentOwnerExplicitlyIncluded",
                c => new
                    {
                        BaseActionItem_Id = c.Int(nullable: false),
                        DocumentOwner_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.BaseActionItem_Id, t.DocumentOwner_Id })
                .ForeignKey("dbo.BaseActionItem", t => t.BaseActionItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.DocumentOwner_Id, cascadeDelete: true)
                .Index(t => t.BaseActionItem_Id)
                .Index(t => t.DocumentOwner_Id);

            CreateTable(
                "dbo.BaseActionItemDocumentOwnerSelfExempt",
                c => new
                    {
                        BaseActionItem_Id = c.Int(nullable: false),
                        DocumentOwner_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.BaseActionItem_Id, t.DocumentOwner_Id })
                .ForeignKey("dbo.BaseActionItem", t => t.BaseActionItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.DocumentOwner_Id, cascadeDelete: true)
                .Index(t => t.BaseActionItem_Id)
                .Index(t => t.DocumentOwner_Id);

            CreateTable(
                "dbo.AgendaActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaItem_Id);

            CreateTable(
                "dbo.RecordActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ReportAgendaItem_Id = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.ReportAgendaItem_Id);

            AddColumn("dbo.RecordActionItemResponse", "RecordActionItem_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.RecordActionItemResponse", "RecordActionItem_Id");
            AddForeignKey("dbo.RecordActionItemResponse", "RecordActionItem_Id", "dbo.RecordActionItem", "Id");
            DropColumn("dbo.RecordActionItemResponse", "MeetingActionItemId");
            DropTable("dbo.MeetingActionItem");
            DropTable("dbo.ActionItem");
            DropTable("dbo.ActionItemNations");
        }

        public override void Down()
        {
            CreateTable(
                "dbo.ActionItemNations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingActionItemId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        IsIncluded = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.ActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ActionItemNumber = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.MeetingActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Deadline = c.DateTime(nullable: false),
                        Description = c.String(nullable: false),
                        SilenceProcedure = c.Boolean(nullable: false),
                        All = c.Boolean(nullable: false),
                        OpenClosed = c.Boolean(nullable: false),
                        Status = c.String(),
                        CarryOver = c.Boolean(nullable: false),
                        ActionItemId = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        ReportAgendaItemId = c.Int(),
                        AgendaItemId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);

            AddColumn("dbo.RecordActionItemResponse", "MeetingActionItemId", c => c.Int(nullable: false));
            DropForeignKey("dbo.RecordActionItem", "ReportAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.RecordActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.AgendaActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItem", "MeetingRaisedAt_Id", "dbo.Meeting");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.RecordActionItemResponse", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropIndex("dbo.RecordActionItem", new[] { "ReportAgendaItem_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaItem_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.RecordActionItemResponse", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "MeetingRaisedAt_Id" });
            DropColumn("dbo.RecordActionItemResponse", "RecordActionItem_Id");
            DropTable("dbo.RecordActionItem");
            DropTable("dbo.AgendaActionItem");
            DropTable("dbo.BaseActionItemDocumentOwnerSelfExempt");
            DropTable("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded");
            DropTable("dbo.BaseActionItem");
            CreateIndex("dbo.RecordActionItemResponse", "MeetingActionItemId");
            CreateIndex("dbo.ActionItemNations", "NationId");
            CreateIndex("dbo.ActionItemNations", "MeetingActionItemId");
            CreateIndex("dbo.ActionItem", "MeetingId");
            CreateIndex("dbo.MeetingActionItem", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.MeetingActionItem", "AgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "ReportAgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "MeetingId");
            CreateIndex("dbo.MeetingActionItem", "ActionItemId");
            RenameTable(name: "dbo.RecordActionItemResponse", newName: "ActionItemResponse");
            AddForeignKey("dbo.ActionItemResponse", "MeetingActionItemId", "dbo.MeetingActionItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MeetingActionItem", "ReportAgendaItemId", "dbo.ReportAgendaItem", "Id");
            AddForeignKey("dbo.MeetingActionItem", "MeetingId", "dbo.Meeting", "Id");
            AddForeignKey("dbo.ActionItemNations", "MeetingActionItemId", "dbo.MeetingActionItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ActionItemNations", "NationId", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.MeetingActionItem", "AgendaItemId", "dbo.AgendaItem", "Id");
            AddForeignKey("dbo.MeetingActionItem", "ActionItemId", "dbo.ActionItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
