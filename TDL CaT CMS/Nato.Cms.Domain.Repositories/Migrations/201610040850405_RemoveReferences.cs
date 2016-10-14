namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RemoveReferences : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReportReference", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportReference", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.References", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.References", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.References", "RevisionId", "dbo.Revision");
            DropIndex("dbo.ReportReference", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportReference", new[] { "RevisionId" });
            DropIndex("dbo.ReportReference", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.References", new[] { "AgendaItemId" });
            DropIndex("dbo.References", new[] { "RevisionId" });
            DropIndex("dbo.References", new[] { "IntroducedAtMeeting_Id" });
            DropTable("dbo.ReportReference");
            DropTable("dbo.References");
        }

        public override void Down()
        {
            CreateTable(
                "dbo.References",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AgendaItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.ReportReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        FreeText = c.String(),
                        ReportAgendaItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);

            CreateIndex("dbo.References", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.References", "RevisionId");
            CreateIndex("dbo.References", "AgendaItemId");
            CreateIndex("dbo.ReportReference", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.ReportReference", "RevisionId");
            CreateIndex("dbo.ReportReference", "ReportAgendaItemId");
            AddForeignKey("dbo.References", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
            AddForeignKey("dbo.References", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.References", "AgendaItemId", "dbo.AgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportReference", "ReportAgendaItemId", "dbo.ReportAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportReference", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
        }
    }
}
