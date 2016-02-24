namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAspMembershipGuidToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "AspNetMembershipId", c => c.Guid(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.User", "AspNetMembershipId");
        }
    }
}
