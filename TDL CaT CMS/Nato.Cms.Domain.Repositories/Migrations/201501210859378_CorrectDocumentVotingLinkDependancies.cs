namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CorrectDocumentVotingLinkDependancies : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.Document");
            DropIndex("dbo.DocumentVotingLink", new[] { "DocumentId" });
            AddColumn("dbo.DocumentVotingLink", "RevisionId", c => c.Int(nullable: false));
            CreateIndex("dbo.DocumentVotingLink", "RevisionId");
            AddForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.FileRevision", "Id");
            DropColumn("dbo.DocumentVotingLink", "DocumentId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentVotingLink", "DocumentId", c => c.Int(nullable: false));
            DropForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.FileRevision");
            DropIndex("dbo.DocumentVotingLink", new[] { "RevisionId" });
            DropColumn("dbo.DocumentVotingLink", "RevisionId");
            CreateIndex("dbo.DocumentVotingLink", "DocumentId");
            AddForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.Document", "Id", cascadeDelete: true);
        }
    }
}
