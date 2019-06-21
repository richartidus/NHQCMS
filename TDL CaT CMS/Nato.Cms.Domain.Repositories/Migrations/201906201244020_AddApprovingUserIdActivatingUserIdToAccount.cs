namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddApprovingUserIdActivatingUserIdToAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "ActivatingUserId", c => c.Int(nullable: false));
            AddColumn("dbo.Account", "ApprovingUserId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Account", "ApprovingUserId");
            DropColumn("dbo.Account", "ActivatingUserId");
        }
    }
}
