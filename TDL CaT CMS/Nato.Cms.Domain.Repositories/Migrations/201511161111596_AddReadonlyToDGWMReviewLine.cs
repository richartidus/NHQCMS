namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReadonlyToDGWMReviewLine : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DgwmWorkflowReviewLines", "Readonly", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DgwmWorkflowReviewLines", "Readonly");
        }
    }
}
