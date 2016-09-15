namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RefactorActions : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting");
            RenameTable(name: "dbo.Action", newName: "AgendaAction");
            RenameTable(name: "dbo.ReportAction", newName: "RecordAction");
            DropIndex("dbo.RecordAction", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.AgendaAction", new[] { "IntroducedAtMeeting_Id" });
            RenameColumn(table: "dbo.AgendaAction", name: "Agenda_Item_Id", newName: "AgendaItem_Id");
            RenameColumn(table: "dbo.RecordAction", name: "ReportAgendaItemId", newName: "ReportAgendaItem_Id");
            RenameIndex(table: "dbo.AgendaAction", name: "IX_Agenda_Item_Id", newName: "IX_AgendaItem_Id");
            RenameIndex(table: "dbo.RecordAction", name: "IX_ReportAgendaItemId", newName: "IX_ReportAgendaItem_Id");
            DropPrimaryKey("dbo.AgendaAction");
            DropPrimaryKey("dbo.RecordAction");
            CreateTable(
                "dbo.BaseAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 256),
                        Archived = c.Boolean(nullable: false),
                        CarriedOverFrom_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.CarriedOverFrom_Id)
                .Index(t => t.CarriedOverFrom_Id);

            AddColumn("dbo.RecordAction", "Comments", c => c.String());
            AddColumn("dbo.RecordAction", "State", c => c.Int(nullable: false));
            AlterColumn("dbo.AgendaAction", "Id", c => c.Int(nullable: false));
            AlterColumn("dbo.RecordAction", "Id", c => c.Int(nullable: false));
            AlterColumn("dbo.RecordAction", "Status", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.AgendaAction", "Id");
            AddPrimaryKey("dbo.RecordAction", "Id");
            CreateIndex("dbo.AgendaAction", "Id");
            CreateIndex("dbo.RecordAction", "Id");
            AddForeignKey("dbo.AgendaAction", "Id", "dbo.BaseAction", "Id");
            AddForeignKey("dbo.RecordAction", "Id", "dbo.BaseAction", "Id");
            DropColumn("dbo.AgendaAction", "Description");
            DropColumn("dbo.AgendaAction", "Position");
            DropColumn("dbo.AgendaAction", "Archived");
            DropColumn("dbo.AgendaAction", "IntroducedAtMeeting_Id");
            DropColumn("dbo.RecordAction", "Order");
            DropColumn("dbo.RecordAction", "Description");
            DropColumn("dbo.RecordAction", "IsDeleted");
            DropColumn("dbo.RecordAction", "FreeText");
            DropColumn("dbo.RecordAction", "AddToNextAgenda");
            DropColumn("dbo.RecordAction", "Archived");
            DropColumn("dbo.RecordAction", "IntroducedAtMeeting_Id");
        }

        public override void Down()
        {
            AddColumn("dbo.RecordAction", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.RecordAction", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.RecordAction", "AddToNextAgenda", c => c.Boolean(nullable: false));
            AddColumn("dbo.RecordAction", "FreeText", c => c.String());
            AddColumn("dbo.RecordAction", "IsDeleted", c => c.Boolean(nullable: false));
            AddColumn("dbo.RecordAction", "Description", c => c.String(nullable: false, maxLength: 256));
            AddColumn("dbo.RecordAction", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.AgendaAction", "IntroducedAtMeeting_Id", c => c.Int());
            AddColumn("dbo.AgendaAction", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.AgendaAction", "Position", c => c.Int(nullable: false));
            AddColumn("dbo.AgendaAction", "Description", c => c.String(nullable: false, maxLength: 256));
            DropForeignKey("dbo.RecordAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.AgendaAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.BaseAction", "CarriedOverFrom_Id", "dbo.BaseAction");
            DropIndex("dbo.RecordAction", new[] { "Id" });
            DropIndex("dbo.AgendaAction", new[] { "Id" });
            DropIndex("dbo.BaseAction", new[] { "CarriedOverFrom_Id" });
            DropPrimaryKey("dbo.RecordAction");
            DropPrimaryKey("dbo.AgendaAction");
            AlterColumn("dbo.RecordAction", "Status", c => c.String());
            AlterColumn("dbo.RecordAction", "Id", c => c.Int(nullable: false, identity: true));
            AlterColumn("dbo.AgendaAction", "Id", c => c.Int(nullable: false, identity: true));
            DropColumn("dbo.RecordAction", "State");
            DropColumn("dbo.RecordAction", "Comments");
            DropTable("dbo.BaseAction");
            AddPrimaryKey("dbo.RecordAction", "Id");
            AddPrimaryKey("dbo.AgendaAction", "Id");
            RenameIndex(table: "dbo.RecordAction", name: "IX_ReportAgendaItem_Id", newName: "IX_ReportAgendaItemId");
            RenameIndex(table: "dbo.AgendaAction", name: "IX_AgendaItem_Id", newName: "IX_Agenda_Item_Id");
            RenameColumn(table: "dbo.RecordAction", name: "ReportAgendaItem_Id", newName: "ReportAgendaItemId");
            RenameColumn(table: "dbo.AgendaAction", name: "AgendaItem_Id", newName: "Agenda_Item_Id");
            CreateIndex("dbo.AgendaAction", "IntroducedAtMeeting_Id");
            CreateIndex("dbo.RecordAction", "IntroducedAtMeeting_Id");
            RenameTable(name: "dbo.RecordAction", newName: "ReportAction");
            RenameTable(name: "dbo.AgendaAction", newName: "Action");
            AddForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
        }
    }
}
