namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentCollaboration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentCollaborations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TargetEndDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Revision_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .Index(t => t.Revision_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentCollaborations", "Revision_Id", "dbo.Revision");
            DropIndex("dbo.DocumentCollaborations", new[] { "Revision_Id" });
            DropTable("dbo.DocumentCollaborations");
        }
    }
}
