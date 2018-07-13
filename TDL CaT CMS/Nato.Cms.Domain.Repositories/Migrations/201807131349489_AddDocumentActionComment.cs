namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentActionComment : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentActionComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        TimeSubmitted = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Author_Id = c.Int(),
                        Document_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Author_Id)
                .ForeignKey("dbo.ImsDocument", t => t.Document_Id)
                .Index(t => t.Author_Id)
                .Index(t => t.Document_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentActionComment", "Document_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.DocumentActionComment", "Author_Id", "dbo.User");
            DropIndex("dbo.DocumentActionComment", new[] { "Document_Id" });
            DropIndex("dbo.DocumentActionComment", new[] { "Author_Id" });
            DropTable("dbo.DocumentActionComment");
        }
    }
}
