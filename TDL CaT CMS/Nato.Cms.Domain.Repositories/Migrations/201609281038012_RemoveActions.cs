namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveActions : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportAction", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            DropIndex("dbo.Action", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ReportAction", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportAction", new[] { "IntroducedAtMeeting_Id" });
            DropTable("dbo.Action");
            DropTable("dbo.ReportAction");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.ReportAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 256),
                        IsDeleted = c.Boolean(nullable: false),
                        FreeText = c.String(),
                        Status = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportAgendaItemId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Action",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Description = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        Agenda_Item_Id = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.ReportAction", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.ReportAction", "ReportAgendaItemId");
            CreateIndex("dbo.Action", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.Action", "Agenda_Item_Id");
            AddForeignKey("dbo.ReportAction", "ReportAgendaItemId", "dbo.ReportAgendaItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem", "Id", cascadeDelete: true);
        }
    }
}
