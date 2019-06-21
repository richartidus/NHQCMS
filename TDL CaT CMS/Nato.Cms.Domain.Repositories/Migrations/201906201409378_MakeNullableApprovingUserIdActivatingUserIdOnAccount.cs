namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeNullableApprovingUserIdActivatingUserIdOnAccount : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Account", "ActivatingUserId", c => c.Int());
            AlterColumn("dbo.Account", "ApprovingUserId", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Account", "ApprovingUserId", c => c.Int(nullable: false));
            AlterColumn("dbo.Account", "ActivatingUserId", c => c.Int(nullable: false));
        }
    }
}
