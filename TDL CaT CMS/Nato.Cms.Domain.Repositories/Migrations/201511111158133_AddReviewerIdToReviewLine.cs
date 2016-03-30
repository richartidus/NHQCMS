namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReviewerIdToReviewLine : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "Reviewer_Id", "dbo.User");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "Reviewer_Id" });
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "Reviewer_Id", newName: "ReviewerId");
            AlterColumn("dbo.DgwmWorkflowReviewLines", "ReviewerId", c => c.Int(nullable: false));
            CreateIndex("dbo.DgwmWorkflowReviewLines", "ReviewerId");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "ReviewerId" });
            AlterColumn("dbo.DgwmWorkflowReviewLines", "ReviewerId", c => c.Int());
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "ReviewerId", newName: "Reviewer_Id");
            CreateIndex("dbo.DgwmWorkflowReviewLines", "Reviewer_Id");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "Reviewer_Id", "dbo.User", "Id");
        }
    }
}
