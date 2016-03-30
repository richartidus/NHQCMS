namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActionItemResponseChangeFromDocumentToRevision : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ActionItemResponse", name: "DocumentId", newName: "RevisionId");
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_DocumentId", newName: "IX_RevisionId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_RevisionId", newName: "IX_DocumentId");
            RenameColumn(table: "dbo.ActionItemResponse", name: "RevisionId", newName: "DocumentId");
        }
    }
}
