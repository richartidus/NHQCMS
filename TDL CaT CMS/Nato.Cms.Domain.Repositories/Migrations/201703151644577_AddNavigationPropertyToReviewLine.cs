namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNavigationPropertyToReviewLine : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "DgwmWorkflow_Id", newName: "Workflow_Id");
            RenameIndex(table: "dbo.DgwmWorkflowReviewLines", name: "IX_DgwmWorkflow_Id", newName: "IX_Workflow_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.DgwmWorkflowReviewLines", name: "IX_Workflow_Id", newName: "IX_DgwmWorkflow_Id");
            RenameColumn(table: "dbo.DgwmWorkflowReviewLines", name: "Workflow_Id", newName: "DgwmWorkflow_Id");
        }
    }
}
