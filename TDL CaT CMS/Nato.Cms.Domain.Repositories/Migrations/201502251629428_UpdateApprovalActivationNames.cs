namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateApprovalActivationNames : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "Approved", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "Activated", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "ApprovedByHoD");
            DropColumn("dbo.Account", "ApprovedByManager");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Account", "ApprovedByManager", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "ApprovedByHoD", c => c.Boolean(nullable: false));
            DropColumn("dbo.Account", "Activated");
            DropColumn("dbo.Account", "Approved");
        }
    }
}
