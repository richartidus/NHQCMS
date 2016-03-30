namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddListOfCommunitiesToNation : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Nation", "CommunityId", "dbo.Community");
            AddColumn("dbo.Nation", "Community_Id", c => c.Int());
            AddColumn("dbo.Community", "Nation_Id", c => c.Int());
            CreateIndex("dbo.Community", "Nation_Id");
            CreateIndex("dbo.Nation", "Community_Id");
            AddForeignKey("dbo.Community", "Nation_Id", "dbo.Nation", "Id");
            AddForeignKey("dbo.Nation", "Community_Id", "dbo.Community", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Nation", "Community_Id", "dbo.Community");
            DropForeignKey("dbo.Community", "Nation_Id", "dbo.Nation");
            DropIndex("dbo.Nation", new[] { "Community_Id" });
            DropIndex("dbo.Community", new[] { "Nation_Id" });
            DropColumn("dbo.Community", "Nation_Id");
            DropColumn("dbo.Nation", "Community_Id");
            AddForeignKey("dbo.Nation", "CommunityId", "dbo.Community", "Id", cascadeDelete: true);
        }
    }
}
