namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CorrectRevisionDocumentRelationship : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Revision", "Document_Id", "dbo.Document");
            DropIndex("dbo.Revision", new[] { "Document_Id" });
            AlterColumn("dbo.Revision", "Document_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.Revision", "Document_Id");
            AddForeignKey("dbo.Revision", "Document_Id", "dbo.Document", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Revision", "Document_Id", "dbo.Document");
            DropIndex("dbo.Revision", new[] { "Document_Id" });
            AlterColumn("dbo.Revision", "Document_Id", c => c.Int());
            CreateIndex("dbo.Revision", "Document_Id");
            AddForeignKey("dbo.Revision", "Document_Id", "dbo.Document", "Id");
        }
    }
}
