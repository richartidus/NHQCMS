namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateViewConfiguration : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ImsDocumentViewConfiguration", new[] { "Document_Id" });
            RenameColumn(table: "dbo.ImsDocumentViewConfiguration", name: "Document_Id", newName: "ImsDocumentId");
            CreateIndex("dbo.ImsDocumentViewConfiguration", "ImsDocumentId", unique: true, name: "unique_Document");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ImsDocumentViewConfiguration", "unique_Document");
            RenameColumn(table: "dbo.ImsDocumentViewConfiguration", name: "ImsDocumentId", newName: "Document_Id");
            CreateIndex("dbo.ImsDocumentViewConfiguration", "Document_Id");
        }
    }
}
