namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsNatoCommunityToCommunity : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Community", "IsNatoCommunity", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Community", "IsNatoCommunity");
        }
    }
}
