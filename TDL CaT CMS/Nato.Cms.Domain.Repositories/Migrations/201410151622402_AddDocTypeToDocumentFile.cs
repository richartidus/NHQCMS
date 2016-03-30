namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocTypeToDocumentFile : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "DocTypeId", c => c.Int(nullable: false));
            CreateIndex("dbo.DocumentFile", "DocTypeId");
            AddForeignKey("dbo.DocumentFile", "DocTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "DocTypeId", "dbo.DocumentType");
            DropIndex("dbo.DocumentFile", new[] { "DocTypeId" });
            DropColumn("dbo.DocumentFile", "DocTypeId");
        }
    }
}
