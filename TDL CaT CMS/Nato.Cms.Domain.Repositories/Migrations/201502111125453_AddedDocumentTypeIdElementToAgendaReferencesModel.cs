namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedDocumentTypeIdElementToAgendaReferencesModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.References", "DocumentTypeId", c => c.Int(nullable: false));
            CreateIndex("dbo.References", "DocumentTypeId");
            AddForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType");
            DropIndex("dbo.References", new[] { "DocumentTypeId" });
            DropColumn("dbo.References", "DocumentTypeId");
        }
    }
}
