namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedMeetingReportModels : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ReportSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        Use_Next_Agenda = c.Boolean(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.ReportAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        ReportSectionHeaderId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ReportSectionHeader", t => t.ReportSectionHeaderId, cascadeDelete: true)
                .Index(t => t.ReportSectionHeaderId);
            
            CreateTable(
                "dbo.ReportReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        ReportAgendaItemId = c.Int(nullable: false),
                        DocumentId = c.Int(nullable: false),
                        DocumentTypeId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FileRevision", t => t.DocumentId)
                .ForeignKey("dbo.DocumentType", t => t.DocumentTypeId, cascadeDelete: true)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItemId, cascadeDelete: true)
                .Index(t => t.ReportAgendaItemId)
                .Index(t => t.DocumentId)
                .Index(t => t.DocumentTypeId);
            
            CreateTable(
                "dbo.ReportAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        Description = c.String(nullable: false),
                        ReportAgendaItemId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItemId, cascadeDelete: true)
                .Index(t => t.ReportAgendaItemId);
            
            CreateTable(
                "dbo.Report",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Report", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.ReportAction", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ReportReference", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ReportReference", "DocumentTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.ReportReference", "DocumentId", "dbo.FileRevision");
            DropForeignKey("dbo.ReportAgendaItem", "ReportSectionHeaderId", "dbo.ReportSectionHeader");
            DropForeignKey("dbo.ReportSectionHeader", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.Report", new[] { "MeetingId" });
            DropIndex("dbo.ReportAction", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportReference", new[] { "DocumentTypeId" });
            DropIndex("dbo.ReportReference", new[] { "DocumentId" });
            DropIndex("dbo.ReportReference", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportAgendaItem", new[] { "ReportSectionHeaderId" });
            DropIndex("dbo.ReportSectionHeader", new[] { "MeetingId" });
            DropTable("dbo.Report");
            DropTable("dbo.ReportAction");
            DropTable("dbo.ReportReference");
            DropTable("dbo.ReportAgendaItem");
            DropTable("dbo.ReportSectionHeader");
        }
    }
}
