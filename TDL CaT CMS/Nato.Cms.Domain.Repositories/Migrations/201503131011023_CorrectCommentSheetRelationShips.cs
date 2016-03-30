namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CorrectCommentSheetRelationShips : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposal_Id" });
            AlterColumn("dbo.CommentSheet", "ChangeProposal_Id", c => c.Int());
            CreateIndex("dbo.CommentSheet", "ChangeProposal_Id");
        }
        
        public override void Down()
        {
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposal_Id" });
            AlterColumn("dbo.CommentSheet", "ChangeProposal_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.CommentSheet", "ChangeProposal_Id");
        }
    }
}
