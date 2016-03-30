namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRevisionFromActionItemResponse : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ActionItemResponse", "FK_dbo.ActionItemResponse_dbo.Document_DocumentId");
            DropForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision");
            DropIndex("dbo.ActionItemResponse", new[] { "RevisionId" });
            DropColumn("dbo.ActionItemResponse", "RevisionId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ActionItemResponse", "RevisionId", c => c.Int(nullable: false));
            CreateIndex("dbo.ActionItemResponse", "RevisionId");
            AddForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
        }
    }
}
