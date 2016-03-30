namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReportReferencesRemoveDocumentType : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReportReference", "DocumentTypeId", "dbo.DocumentType");
            DropIndex("dbo.ReportReference", new[] { "DocumentTypeId" });
            RenameColumn(table: "dbo.References", name: "DocumentId", newName: "RevisionId");
            RenameColumn(table: "dbo.ReportReference", name: "DocumentId", newName: "RevisionId");
            RenameIndex(table: "dbo.References", name: "IX_DocumentId", newName: "IX_RevisionId");
            RenameIndex(table: "dbo.ReportReference", name: "IX_DocumentId", newName: "IX_RevisionId");
            DropColumn("dbo.ReportReference", "DocumentTypeId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ReportReference", "DocumentTypeId", c => c.Int(nullable: false));
            RenameIndex(table: "dbo.ReportReference", name: "IX_RevisionId", newName: "IX_DocumentId");
            RenameIndex(table: "dbo.References", name: "IX_RevisionId", newName: "IX_DocumentId");
            RenameColumn(table: "dbo.ReportReference", name: "RevisionId", newName: "DocumentId");
            RenameColumn(table: "dbo.References", name: "RevisionId", newName: "DocumentId");
            CreateIndex("dbo.ReportReference", "DocumentTypeId");
            AddForeignKey("dbo.ReportReference", "DocumentTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
        }
    }
}
