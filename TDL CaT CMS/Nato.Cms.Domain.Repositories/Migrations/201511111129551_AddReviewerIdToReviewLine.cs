namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReviewerIdToReviewLine : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "Reviewer_Id", newName: "ReviewerId");
            RenameIndex(table: "dbo.DgwmWorkflowReviewLines", name: "IX_Reviewer_Id", newName: "IX_ReviewerId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.DgwmWorkflowReviewLines", name: "IX_ReviewerId", newName: "IX_Reviewer_Id");
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "ReviewerId", newName: "Reviewer_Id");
        }
    }
}
