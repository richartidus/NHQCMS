namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorReferences : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BaseReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        CarriedOverFrom_Id = c.Int(),
                        Revision_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.CarriedOverFrom_Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .Index(t => t.CarriedOverFrom_Id)
                .Index(t => t.Revision_Id);
            
            CreateTable(
                "dbo.AgendaReference",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaAgendaItem_Id);
            
            CreateTable(
                "dbo.RecordReference",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                        Comments = c.String(),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.RecordAgendaItem_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.RecordReference", "RecordAgendaItem_Id", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.RecordReference", "Id", "dbo.BaseReference");
            DropForeignKey("dbo.AgendaReference", "AgendaAgendaItem_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.AgendaReference", "Id", "dbo.BaseReference");
            DropForeignKey("dbo.BaseReference", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.BaseReference", "CarriedOverFrom_Id", "dbo.BaseReference");
            DropIndex("dbo.RecordReference", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordReference", new[] { "Id" });
            DropIndex("dbo.AgendaReference", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaReference", new[] { "Id" });
            DropIndex("dbo.BaseReference", new[] { "Revision_Id" });
            DropIndex("dbo.BaseReference", new[] { "CarriedOverFrom_Id" });
            DropTable("dbo.RecordReference");
            DropTable("dbo.AgendaReference");
            DropTable("dbo.BaseReference");
        }
    }
}
