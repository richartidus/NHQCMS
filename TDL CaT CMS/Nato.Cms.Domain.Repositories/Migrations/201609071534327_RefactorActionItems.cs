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
            DropForeignKey("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ActionItemResponse", "MeetingActionItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.ActionItemResponse", "UserId", "dbo.User");
            DropIndex("dbo.MeetingActionItem", new[] { "ActionItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "MeetingId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ActionItem", new[] { "MeetingId" });
            DropIndex("dbo.ActionItemNations", new[] { "MeetingActionItemId" });
            DropIndex("dbo.ActionItemNations", new[] { "NationId" });
            DropIndex("dbo.ActionItemResponse", new[] { "UserId" });
            DropIndex("dbo.ActionItemResponse", new[] { "MeetingActionItemId" });
            DropIndex("dbo.ActionItemResponse", new[] { "RevisionId" });
            DropIndex("dbo.ActionItemResponse", new[] { "IntroducedAtMeeting_Id" });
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
                        CarriedOverFrom_Id = c.Int(),
                        MeetingRaisedAt_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.CarriedOverFrom_Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingRaisedAt_Id)
                .Index(t => t.CarriedOverFrom_Id)
                .Index(t => t.MeetingRaisedAt_Id);
            
            CreateTable(
                "dbo.RecordActionItemResponse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreatedAt = c.DateTimeOffset(nullable: false, precision: 7),
                        Archived = c.Boolean(nullable: false),
                        CreatedBy_Id = c.Int(),
                        RecordActionItem_Id = c.Int(nullable: false),
                        Revision_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.CreatedBy_Id)
                .ForeignKey("dbo.RecordActionItem", t => t.RecordActionItem_Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id)
                .Index(t => t.CreatedBy_Id)
                .Index(t => t.RecordActionItem_Id)
                .Index(t => t.Revision_Id);
            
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
            
            DropTable("dbo.MeetingActionItem");
            DropTable("dbo.ActionItem");
            DropTable("dbo.ActionItemNations");
            DropTable("dbo.ActionItemResponse");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.ActionItemResponse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        MeetingActionItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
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
            
            DropForeignKey("dbo.RecordActionItem", "ReportAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.RecordActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.AgendaActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.RecordActionItemResponse", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.RecordActionItemResponse", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.RecordActionItemResponse", "CreatedBy_Id", "dbo.User");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItem", "MeetingRaisedAt_Id", "dbo.Meeting");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItem", "CarriedOverFrom_Id", "dbo.BaseActionItem");
            DropIndex("dbo.RecordActionItem", new[] { "ReportAgendaItem_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaItem_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.RecordActionItemResponse", new[] { "Revision_Id" });
            DropIndex("dbo.RecordActionItemResponse", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.RecordActionItemResponse", new[] { "CreatedBy_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "MeetingRaisedAt_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "CarriedOverFrom_Id" });
            DropTable("dbo.RecordActionItem");
            DropTable("dbo.AgendaActionItem");
            DropTable("dbo.BaseActionItemDocumentOwnerSelfExempt");
            DropTable("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded");
            DropTable("dbo.RecordActionItemResponse");
            DropTable("dbo.BaseActionItem");
            CreateIndex("dbo.ActionItemResponse", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.ActionItemResponse", "RevisionId");
            CreateIndex("dbo.ActionItemResponse", "MeetingActionItemId");
            CreateIndex("dbo.ActionItemResponse", "UserId");
            CreateIndex("dbo.ActionItemNations", "NationId");
            CreateIndex("dbo.ActionItemNations", "MeetingActionItemId");
            CreateIndex("dbo.ActionItem", "MeetingId");
            CreateIndex("dbo.MeetingActionItem", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.MeetingActionItem", "AgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "ReportAgendaItemId");
            CreateIndex("dbo.MeetingActionItem", "MeetingId");
            CreateIndex("dbo.MeetingActionItem", "ActionItemId");
            AddForeignKey("dbo.ActionItemResponse", "UserId", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ActionItemResponse", "MeetingActionItemId", "dbo.MeetingActionItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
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
