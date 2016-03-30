namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateUserAndAccountProperties : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "Status", c => c.Int(nullable: false));
            AddColumn("dbo.Account", "ApprovedByHoD", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "ApprovedByManager", c => c.Boolean(nullable: false));
            DropColumn("dbo.User", "Status");
        }
        
        public override void Down()
        {
            AddColumn("dbo.User", "Status", c => c.Int(nullable: false));
            DropColumn("dbo.Account", "ApprovedByManager");
            DropColumn("dbo.Account", "ApprovedByHoD");
            DropColumn("dbo.Account", "Status");
        }
    }
}
