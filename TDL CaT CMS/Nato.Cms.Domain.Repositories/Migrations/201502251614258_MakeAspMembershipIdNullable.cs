namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeAspMembershipIdNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "AspNetMembershipId", c => c.Guid());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "AspNetMembershipId", c => c.Guid(nullable: false));
        }
    }
}
