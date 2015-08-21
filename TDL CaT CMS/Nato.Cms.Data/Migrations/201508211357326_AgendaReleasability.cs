namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgendaReleasability : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AgendaReleasabilities",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        Classification_Id = c.Int(),
                        Meeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classification", t => t.Classification_Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id)
                .Index(t => t.Classification_Id)
                .Index(t => t.Meeting_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgendaReleasabilities", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.AgendaReleasabilities", "Classification_Id", "dbo.Classification");
            DropIndex("dbo.AgendaReleasabilities", new[] { "Meeting_Id" });
            DropIndex("dbo.AgendaReleasabilities", new[] { "Classification_Id" });
            DropTable("dbo.AgendaReleasabilities");
        }
    }
}
