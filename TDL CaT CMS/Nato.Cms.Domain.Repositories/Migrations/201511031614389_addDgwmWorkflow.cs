namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addDgwmWorkflow : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DgwmWorkflow",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        Document_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Document_Id)
                .Index(t => t.Document_Id);
            
            CreateTable(
                "dbo.DgwmWorkflowReviewLines",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReviewerType = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Reviewer_Id = c.Int(),
                        DgwmWorkflow_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Reviewer_Id)
                .ForeignKey("dbo.DgwmWorkflow", t => t.DgwmWorkflow_Id)
                .Index(t => t.Reviewer_Id)
                .Index(t => t.DgwmWorkflow_Id);
            
            CreateTable(
                "dbo.DgwmWorkflowComments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(),
                        CommentTime = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(),
                        DgwmWorkflowReviewLine_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .ForeignKey("dbo.DgwmWorkflowReviewLines", t => t.DgwmWorkflowReviewLine_Id)
                .Index(t => t.User_Id)
                .Index(t => t.DgwmWorkflowReviewLine_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "DgwmWorkflow_Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "Reviewer_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowComments", "DgwmWorkflowReviewLine_Id", "dbo.DgwmWorkflowReviewLines");
            DropForeignKey("dbo.DgwmWorkflowComments", "User_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflow", "Document_Id", "dbo.ImsDocument");
            DropIndex("dbo.DgwmWorkflowComments", new[] { "DgwmWorkflowReviewLine_Id" });
            DropIndex("dbo.DgwmWorkflowComments", new[] { "User_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "DgwmWorkflow_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "Reviewer_Id" });
            DropIndex("dbo.DgwmWorkflow", new[] { "Document_Id" });
            DropTable("dbo.DgwmWorkflowComments");
            DropTable("dbo.DgwmWorkflowReviewLines");
            DropTable("dbo.DgwmWorkflow");
        }
    }
}
