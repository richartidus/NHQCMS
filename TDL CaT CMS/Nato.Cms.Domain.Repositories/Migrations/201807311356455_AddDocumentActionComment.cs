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
                        Comment = c.String(nullable: false, maxLength: 254),
                        TimeSubmitted = c.DateTimeOffset(nullable: false, precision: 7),
                        Archived = c.Boolean(nullable: false),
                        Author_Id = c.Int(nullable: false),
                        Document_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Author_Id, cascadeDelete: true)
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
