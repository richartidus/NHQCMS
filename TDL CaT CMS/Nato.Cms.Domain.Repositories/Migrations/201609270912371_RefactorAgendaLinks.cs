namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RefactorAgendaLinks : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SectionHeader", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.Agenda", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.SectionHeader", new[] { "MeetingId" });
            DropIndex("dbo.Agenda", new[] { "MeetingId" });
            DropPrimaryKey("dbo.Agenda");
            DropColumn("dbo.Agenda", "Id");
            RenameColumn(table: "dbo.Agenda", name: "MeetingId", newName: "Id");
            AddColumn("dbo.SectionHeader", "Agenda_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.Agenda", "Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.Agenda", "Id");
            CreateIndex("dbo.Agenda", "Id");
            CreateIndex("dbo.SectionHeader", "Agenda_Id");
            AddForeignKey("dbo.SectionHeader", "Agenda_Id", "dbo.Agenda", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Agenda", "Id", "dbo.Meeting", "Id");
            DropColumn("dbo.SectionHeader", "MeetingId");
        }

        public override void Down()
        {
            AddColumn("dbo.SectionHeader", "MeetingId", c => c.Int(nullable: false));
            DropForeignKey("dbo.Agenda", "Id", "dbo.Meeting");
            DropForeignKey("dbo.SectionHeader", "Agenda_Id", "dbo.Agenda");
            DropIndex("dbo.SectionHeader", new[] { "Agenda_Id" });
            DropIndex("dbo.Agenda", new[] { "Id" });
            DropPrimaryKey("dbo.Agenda");
            AlterColumn("dbo.Agenda", "Id", c => c.Int(nullable: false, identity: true));
            DropColumn("dbo.SectionHeader", "Agenda_Id");
            RenameColumn(table: "dbo.Agenda", name: "Id", newName: "MeetingId");
            AddColumn("dbo.Agenda", "Id", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Agenda", "Id");
            CreateIndex("dbo.Agenda", "MeetingId");
            CreateIndex("dbo.SectionHeader", "MeetingId");
            AddForeignKey("dbo.Agenda", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
            AddForeignKey("dbo.SectionHeader", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
