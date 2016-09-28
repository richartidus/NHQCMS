namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorActions : DbMigration
    {
        public override void Up()
        {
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
            
            CreateTable(
                "dbo.AgendaAction",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaItem_Id);
            
            CreateTable(
                "dbo.RecordAction",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ReportAgendaItem_Id = c.Int(nullable: false),
                        Comments = c.String(),
                        Status = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.ReportAgendaItem_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.RecordAction", "ReportAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.RecordAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.AgendaAction", "AgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.AgendaAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.BaseAction", "CarriedOverFrom_Id", "dbo.BaseAction");
            DropIndex("dbo.RecordAction", new[] { "ReportAgendaItem_Id" });
            DropIndex("dbo.RecordAction", new[] { "Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaItem_Id" });
            DropIndex("dbo.AgendaAction", new[] { "Id" });
            DropIndex("dbo.BaseAction", new[] { "CarriedOverFrom_Id" });
            DropTable("dbo.RecordAction");
            DropTable("dbo.AgendaAction");
            DropTable("dbo.BaseAction");
        }
    }
}
