namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveAgendaReleasability : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AgendaReleasabilities", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.AgendaReleasabilities", "Releasability_Id", "dbo.Releasability");
            DropIndex("dbo.AgendaReleasabilities", new[] { "Meeting_Id" });
            DropIndex("dbo.AgendaReleasabilities", new[] { "Releasability_Id" });
            AddColumn("dbo.Meeting", "Releasability_Id", c => c.Int());
            CreateIndex("dbo.Meeting", "Releasability_Id");
            AddForeignKey("dbo.Meeting", "Releasability_Id", "dbo.Releasability", "Id");
            DropTable("dbo.AgendaReleasabilities");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.AgendaReleasabilities",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        Meeting_Id = c.Int(nullable: false),
                        Releasability_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.Meeting", "Releasability_Id", "dbo.Releasability");
            DropIndex("dbo.Meeting", new[] { "Releasability_Id" });
            DropColumn("dbo.Meeting", "Releasability_Id");
            CreateIndex("dbo.AgendaReleasabilities", "Releasability_Id");
            CreateIndex("dbo.AgendaReleasabilities", "Meeting_Id");
            AddForeignKey("dbo.AgendaReleasabilities", "Releasability_Id", "dbo.Releasability", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AgendaReleasabilities", "Meeting_Id", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
