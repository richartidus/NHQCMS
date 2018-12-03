namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImsDocumentViewConfiguration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ImsDocumentViewConfiguration",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ShowInList = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Document_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Document_Id)
                .Index(t => t.Document_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsDocumentViewConfiguration", "Document_Id", "dbo.ImsDocument");
            DropIndex("dbo.ImsDocumentViewConfiguration", new[] { "Document_Id" });
            DropTable("dbo.ImsDocumentViewConfiguration");
        }
    }
}
