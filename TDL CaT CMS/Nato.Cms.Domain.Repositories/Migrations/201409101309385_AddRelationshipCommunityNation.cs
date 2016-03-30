namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRelationshipCommunityNation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Nation", "CommunityId", c => c.Int(nullable: false));
            CreateIndex("dbo.Nation", "CommunityId");
            AddForeignKey("dbo.Nation", "CommunityId", "dbo.Community", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Nation", "CommunityId", "dbo.Community");
            DropIndex("dbo.Nation", new[] { "CommunityId" });
            DropColumn("dbo.Nation", "CommunityId");
        }
    }
}
