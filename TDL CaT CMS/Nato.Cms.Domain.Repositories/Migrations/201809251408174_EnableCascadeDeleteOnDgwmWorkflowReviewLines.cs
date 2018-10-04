namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EnableCascadeDeleteOnDgwmWorkflowReviewLines : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "Workflow_Id", "dbo.DgwmWorkflow");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "Workflow_Id" });
            AlterColumn("dbo.DgwmWorkflowReviewLines", "Workflow_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.DgwmWorkflowReviewLines", "Workflow_Id");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "Workflow_Id", "dbo.DgwmWorkflow", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "Workflow_Id", "dbo.DgwmWorkflow");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "Workflow_Id" });
            AlterColumn("dbo.DgwmWorkflowReviewLines", "Workflow_Id", c => c.Int());
            CreateIndex("dbo.DgwmWorkflowReviewLines", "Workflow_Id");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "Workflow_Id", "dbo.DgwmWorkflow", "Id");
        }
    }
}
