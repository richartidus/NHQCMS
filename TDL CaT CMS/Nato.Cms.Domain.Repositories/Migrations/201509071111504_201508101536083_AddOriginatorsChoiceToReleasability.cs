namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _201508101536083_AddOriginatorsChoiceToReleasability : DbMigration
    {
        public override void Up()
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .Index(t => t.Meeting_Id)
                .Index(t => t.Releasability_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgendaReleasabilities", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.AgendaReleasabilities", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.AgendaReleasabilities", new[] { "Releasability_Id" });
            DropIndex("dbo.AgendaReleasabilities", new[] { "Meeting_Id" });
            DropTable("dbo.AgendaReleasabilities");
        }
    }
}
