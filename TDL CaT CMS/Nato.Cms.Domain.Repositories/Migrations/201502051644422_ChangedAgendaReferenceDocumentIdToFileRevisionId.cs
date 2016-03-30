namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangedAgendaReferenceDocumentIdToFileRevisionId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.References", "DocumentId", "dbo.Document");
            AddForeignKey("dbo.References", "DocumentId", "dbo.FileRevision", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.References", "DocumentId", "dbo.FileRevision");
            AddForeignKey("dbo.References", "DocumentId", "dbo.Document", "Id", cascadeDelete: true);
        }
    }
}
