namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorMeetingManagement : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.SectionHeader", newName: "AgendaSectionHeader");
            RenameTable(name: "dbo.Report", newName: "Record");
            DropForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report");
            DropForeignKey("dbo.ReportAgendaItem", "ReportSectionHeaderId", "dbo.ReportSectionHeader");
            DropForeignKey("dbo.AgendaItem", "SectionHeaderId", "dbo.SectionHeader");
            DropForeignKey("dbo.AgendaReference", "AgendaAgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.RecordReference", "RecordAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.AgendaAction", "AgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.RecordAction", "ReportAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.RecordActionItem", "ReportAgendaItem_Id", "dbo.ReportAgendaItem");
            DropIndex("dbo.AgendaItem", new[] { "SectionHeaderId" });
            DropIndex("dbo.ReportAgendaItem", new[] { "ReportSectionHeaderId" });
            DropIndex("dbo.ReportAgendaItem", new[] { "AgendaItemId" });
            DropIndex("dbo.ReportSectionHeader", new[] { "ReportId" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaItem_Id" });
            DropIndex("dbo.RecordAction", new[] { "ReportAgendaItem_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaItem_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "ReportAgendaItem_Id" });
            CreateTable(
                "dbo.AgendaAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        AgendaSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaSectionHeader", t => t.AgendaSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.AgendaSectionHeader_Id);
            
            CreateTable(
                "dbo.RecordActionComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RecordActionItemState = c.Int(nullable: false),
                        Comment = c.String(),
                        Archived = c.Boolean(nullable: false),
                        RecordAction_Id = c.Int(nullable: false),
                        RecordActionItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordAction", t => t.RecordAction_Id)
                .ForeignKey("dbo.RecordActionItem", t => t.RecordActionItem_Id)
                .Index(t => t.RecordAction_Id)
                .Index(t => t.RecordActionItem_Id);
            
            CreateTable(
                "dbo.RecordAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        State = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        AgendaItem_Id = c.Int(),
                        RecordSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaAgendaItem", t => t.AgendaItem_Id)
                .ForeignKey("dbo.RecordSectionHeader", t => t.RecordSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.AgendaItem_Id)
                .Index(t => t.RecordSectionHeader_Id);
            
            CreateTable(
                "dbo.RecordAgendaItemComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.RecordAgendaItem_Id);
            
            CreateTable(
                "dbo.RecordReferenceComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordReference_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordReference", t => t.RecordReference_Id)
                .Index(t => t.RecordReference_Id);
            
            CreateTable(
                "dbo.RecordSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        State = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Record_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Record", t => t.Record_Id, cascadeDelete: true)
                .Index(t => t.Record_Id);
            
            CreateTable(
                "dbo.RecordSectionHeaderComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordSectionHeader", t => t.RecordSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.RecordSectionHeader_Id);
            
            AddColumn("dbo.AgendaActionItem", "AgendaAction_Id", c => c.Int(nullable: false));
            AddColumn("dbo.AgendaActionItem", "AgendaAgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.BaseActionItem", "Description", c => c.String(nullable: false));
            AddColumn("dbo.RecordActionItem", "RecordAction_Id", c => c.Int(nullable: false));
            AddColumn("dbo.RecordActionItem", "RecordAgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.RecordAction", "RecordActionItem_Id", c => c.Int());
            AddColumn("dbo.RecordAction", "RecordAgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.AgendaAction", "AgendaActionItem_Id", c => c.Int());
            AddColumn("dbo.AgendaAction", "AgendaAgendaItem_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.AgendaAction", "AgendaActionItem_Id");
            CreateIndex("dbo.AgendaAction", "AgendaAgendaItem_Id");
            CreateIndex("dbo.RecordAction", "RecordActionItem_Id");
            CreateIndex("dbo.RecordAction", "RecordAgendaItem_Id");
            CreateIndex("dbo.AgendaActionItem", "AgendaAction_Id");
            CreateIndex("dbo.AgendaActionItem", "AgendaAgendaItem_Id");
            CreateIndex("dbo.RecordActionItem", "RecordAction_Id");
            CreateIndex("dbo.RecordActionItem", "RecordAgendaItem_Id");
            AddForeignKey("dbo.AgendaAction", "AgendaActionItem_Id", "dbo.AgendaActionItem", "Id");
            AddForeignKey("dbo.AgendaAction", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RecordAction", "RecordActionItem_Id", "dbo.RecordActionItem", "Id");
            AddForeignKey("dbo.RecordAction", "RecordAgendaItem_Id", "dbo.RecordAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AgendaActionItem", "AgendaAction_Id", "dbo.AgendaAction", "Id");
            AddForeignKey("dbo.AgendaActionItem", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RecordActionItem", "RecordAction_Id", "dbo.RecordAction", "Id");
            AddForeignKey("dbo.RecordActionItem", "RecordAgendaItem_Id", "dbo.RecordAgendaItem", "Id", cascadeDelete: true);
            DropColumn("dbo.AgendaActionItem", "AgendaItem_Id");
            DropColumn("dbo.BaseActionItem", "Action");
            DropColumn("dbo.RecordActionItem", "ReportAgendaItem_Id");
            DropColumn("dbo.RecordActionItem", "Status");
            DropColumn("dbo.RecordAction", "ReportAgendaItem_Id");
            DropColumn("dbo.RecordAction", "Comments");
            DropColumn("dbo.AgendaAction", "AgendaItem_Id");
            DropColumn("dbo.RecordReference", "Comments");
            DropTable("dbo.AgendaItem");
            DropTable("dbo.ReportAgendaItem");
            DropTable("dbo.ReportSectionHeader");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.ReportSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        FreeText = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ReportAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        FreeText = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportSectionHeaderId = c.Int(nullable: false),
                        AgendaItemId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SectionHeaderId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.RecordReference", "Comments", c => c.String());
            AddColumn("dbo.AgendaAction", "AgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.RecordAction", "Comments", c => c.String());
            AddColumn("dbo.RecordAction", "ReportAgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.RecordActionItem", "Status", c => c.Int(nullable: false));
            AddColumn("dbo.RecordActionItem", "ReportAgendaItem_Id", c => c.Int(nullable: false));
            AddColumn("dbo.BaseActionItem", "Action", c => c.String(nullable: false));
            AddColumn("dbo.AgendaActionItem", "AgendaItem_Id", c => c.Int(nullable: false));
            DropForeignKey("dbo.RecordActionItem", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordActionItem", "RecordAction_Id", "dbo.RecordAction");
            DropForeignKey("dbo.AgendaActionItem", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaAction_Id", "dbo.AgendaAction");
            DropForeignKey("dbo.RecordAction", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordAction", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.AgendaAction", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.AgendaAction", "AgendaActionItem_Id", "dbo.AgendaActionItem");
            DropForeignKey("dbo.AgendaAgendaItem", "AgendaSectionHeader_Id", "dbo.AgendaSectionHeader");
            DropForeignKey("dbo.RecordAgendaItem", "RecordSectionHeader_Id", "dbo.RecordSectionHeader");
            DropForeignKey("dbo.RecordSectionHeader", "Record_Id", "dbo.Record");
            DropForeignKey("dbo.RecordSectionHeaderComment", "RecordSectionHeader_Id", "dbo.RecordSectionHeader");
            DropForeignKey("dbo.RecordReferenceComment", "RecordReference_Id", "dbo.RecordReference");
            DropForeignKey("dbo.RecordAgendaItemComment", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordAgendaItem", "AgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.RecordActionComment", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.RecordActionComment", "RecordAction_Id", "dbo.RecordAction");
            DropIndex("dbo.RecordActionItem", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "RecordAction_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaAction_Id" });
            DropIndex("dbo.RecordAction", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordAction", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaActionItem_Id" });
            DropIndex("dbo.RecordSectionHeaderComment", new[] { "RecordSectionHeader_Id" });
            DropIndex("dbo.RecordSectionHeader", new[] { "Record_Id" });
            DropIndex("dbo.RecordReferenceComment", new[] { "RecordReference_Id" });
            DropIndex("dbo.RecordAgendaItemComment", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordAgendaItem", new[] { "RecordSectionHeader_Id" });
            DropIndex("dbo.RecordAgendaItem", new[] { "AgendaItem_Id" });
            DropIndex("dbo.RecordActionComment", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.RecordActionComment", new[] { "RecordAction_Id" });
            DropIndex("dbo.AgendaAgendaItem", new[] { "AgendaSectionHeader_Id" });
            DropColumn("dbo.AgendaAction", "AgendaAgendaItem_Id");
            DropColumn("dbo.AgendaAction", "AgendaActionItem_Id");
            DropColumn("dbo.RecordAction", "RecordAgendaItem_Id");
            DropColumn("dbo.RecordAction", "RecordActionItem_Id");
            DropColumn("dbo.RecordActionItem", "RecordAgendaItem_Id");
            DropColumn("dbo.RecordActionItem", "RecordAction_Id");
            DropColumn("dbo.BaseActionItem", "Description");
            DropColumn("dbo.AgendaActionItem", "AgendaAgendaItem_Id");
            DropColumn("dbo.AgendaActionItem", "AgendaAction_Id");
            DropTable("dbo.RecordSectionHeaderComment");
            DropTable("dbo.RecordSectionHeader");
            DropTable("dbo.RecordReferenceComment");
            DropTable("dbo.RecordAgendaItemComment");
            DropTable("dbo.RecordAgendaItem");
            DropTable("dbo.RecordActionComment");
            DropTable("dbo.AgendaAgendaItem");
            CreateIndex("dbo.RecordActionItem", "ReportAgendaItem_Id");
            CreateIndex("dbo.AgendaActionItem", "AgendaItem_Id");
            CreateIndex("dbo.RecordAction", "ReportAgendaItem_Id");
            CreateIndex("dbo.AgendaAction", "AgendaItem_Id");
            CreateIndex("dbo.ReportSectionHeader", "ReportId");
            CreateIndex("dbo.ReportAgendaItem", "AgendaItemId");
            CreateIndex("dbo.ReportAgendaItem", "ReportSectionHeaderId");
            CreateIndex("dbo.AgendaItem", "SectionHeaderId");
            AddForeignKey("dbo.RecordActionItem", "ReportAgendaItem_Id", "dbo.ReportAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AgendaActionItem", "AgendaItem_Id", "dbo.AgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RecordAction", "ReportAgendaItem_Id", "dbo.ReportAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AgendaAction", "AgendaItem_Id", "dbo.AgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AgendaItem", "SectionHeaderId", "dbo.SectionHeader", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportAgendaItem", "ReportSectionHeaderId", "dbo.ReportSectionHeader", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaItem", "Id");
            RenameTable(name: "dbo.Record", newName: "Report");
            RenameTable(name: "dbo.AgendaSectionHeader", newName: "SectionHeader");
        }
    }
}
