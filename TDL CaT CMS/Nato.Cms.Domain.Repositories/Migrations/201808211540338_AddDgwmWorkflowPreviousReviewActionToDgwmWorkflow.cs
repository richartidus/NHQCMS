namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDgwmWorkflowPreviousReviewActionToDgwmWorkflow : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DgwmWorkflowPreviousReviewAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReviewerType = c.Int(nullable: false),
                        ReviewAction = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        PreviousReviewLine_Id = c.Int(nullable: false),
                        Reviewer_Id = c.Int(),
                        Workflow_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DgwmWorkflowReviewLines", t => t.PreviousReviewLine_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.Reviewer_Id)
                .ForeignKey("dbo.DgwmWorkflow", t => t.Workflow_Id)
                .Index(t => t.PreviousReviewLine_Id)
                .Index(t => t.Reviewer_Id)
                .Index(t => t.Workflow_Id);
            
            AddColumn("dbo.DgwmWorkflow", "SequenceState", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowPreviousReviewAction", "Workflow_Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmWorkflowPreviousReviewAction", "Reviewer_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowPreviousReviewAction", "PreviousReviewLine_Id", "dbo.DgwmWorkflowReviewLines");
            DropIndex("dbo.DgwmWorkflowPreviousReviewAction", new[] { "Workflow_Id" });
            DropIndex("dbo.DgwmWorkflowPreviousReviewAction", new[] { "Reviewer_Id" });
            DropIndex("dbo.DgwmWorkflowPreviousReviewAction", new[] { "PreviousReviewLine_Id" });
            DropColumn("dbo.DgwmWorkflow", "SequenceState");
            DropTable("dbo.DgwmWorkflowPreviousReviewAction");
        }
    }
}
