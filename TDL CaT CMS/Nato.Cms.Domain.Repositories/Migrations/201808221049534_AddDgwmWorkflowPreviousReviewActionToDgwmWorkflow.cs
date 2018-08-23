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
                        Id = c.Int(nullable: false),
                        ReviewerType = c.Int(nullable: false),
                        ReviewAction = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Reviewer_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Reviewer_Id)
                .ForeignKey("dbo.DgwmWorkflow", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.Reviewer_Id);
            
            AddColumn("dbo.DgwmWorkflow", "SequenceState", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowPreviousReviewAction", "Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmWorkflowPreviousReviewAction", "Reviewer_Id", "dbo.User");
            DropIndex("dbo.DgwmWorkflowPreviousReviewAction", new[] { "Reviewer_Id" });
            DropIndex("dbo.DgwmWorkflowPreviousReviewAction", new[] { "Id" });
            DropColumn("dbo.DgwmWorkflow", "SequenceState");
            DropTable("dbo.DgwmWorkflowPreviousReviewAction");
        }
    }
}
