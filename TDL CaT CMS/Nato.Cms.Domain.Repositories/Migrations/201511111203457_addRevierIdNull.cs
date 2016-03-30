namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addRevierIdNull : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "ReviewerId" });
            AlterColumn("dbo.DgwmWorkflowReviewLines", "ReviewerId", c => c.Int());
            CreateIndex("dbo.DgwmWorkflowReviewLines", "ReviewerId");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User");
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "ReviewerId" });
            AlterColumn("dbo.DgwmWorkflowReviewLines", "ReviewerId", c => c.Int(nullable: false));
            CreateIndex("dbo.DgwmWorkflowReviewLines", "ReviewerId");
            AddForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User", "Id", cascadeDelete: true);
        }
    }
}
