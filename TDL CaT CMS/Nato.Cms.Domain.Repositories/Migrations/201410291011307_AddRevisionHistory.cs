namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRevisionHistory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RevisionHistory",
                c => new
                    {
                        ThisDocumentId = c.Int(nullable: false),
                        Id = c.Int(nullable: false, identity: true),
                        OriginalDocumentId = c.Int(nullable: false),
                        RevisionDate = c.DateTime(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Revision = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentFile", t => t.ThisDocumentId, cascadeDelete: true)
                .Index(t => t.ThisDocumentId);
            
            DropColumn("dbo.DocumentFile", "Location");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentFile", "Location", c => c.String(nullable: false, maxLength: 400));
            DropForeignKey("dbo.RevisionHistory", "ThisDocumentId", "dbo.DocumentFile");
            DropIndex("dbo.RevisionHistory", new[] { "ThisDocumentId" });
            DropTable("dbo.RevisionHistory");
        }
    }
}
