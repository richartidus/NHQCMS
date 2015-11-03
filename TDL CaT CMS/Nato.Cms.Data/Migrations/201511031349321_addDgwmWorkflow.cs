namespace Nato.Cms.Data.Migrations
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
                "dbo.DgwmDocumentReviewLines",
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
                        DgwmDocumentReviewLine_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .ForeignKey("dbo.DgwmDocumentReviewLines", t => t.DgwmDocumentReviewLine_Id)
                .Index(t => t.User_Id)
                .Index(t => t.DgwmDocumentReviewLine_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmDocumentReviewLines", "DgwmWorkflow_Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmDocumentReviewLines", "Reviewer_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowComments", "DgwmDocumentReviewLine_Id", "dbo.DgwmDocumentReviewLines");
            DropForeignKey("dbo.DgwmWorkflowComments", "User_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflow", "Document_Id", "dbo.ImsDocument");
            DropIndex("dbo.DgwmWorkflowComments", new[] { "DgwmDocumentReviewLine_Id" });
            DropIndex("dbo.DgwmWorkflowComments", new[] { "User_Id" });
            DropIndex("dbo.DgwmDocumentReviewLines", new[] { "DgwmWorkflow_Id" });
            DropIndex("dbo.DgwmDocumentReviewLines", new[] { "Reviewer_Id" });
            DropIndex("dbo.DgwmWorkflow", new[] { "Document_Id" });
            DropTable("dbo.DgwmWorkflowComments");
            DropTable("dbo.DgwmDocumentReviewLines");
            DropTable("dbo.DgwmWorkflow");
        }
    }
}
