namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addStateToDgwmWorkflow : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DgwmWorkflow", "State", c => c.Int(nullable: false));
            AddColumn("dbo.DgwmWorkflowReviewLines", "ReviewLineState", c => c.Int(nullable: false));
            DropColumn("dbo.DgwmWorkflowReviewLines", "State");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DgwmWorkflowReviewLines", "State", c => c.Int(nullable: false));
            DropColumn("dbo.DgwmWorkflowReviewLines", "ReviewLineState");
            DropColumn("dbo.DgwmWorkflow", "State");
        }
    }
}
