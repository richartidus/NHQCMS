namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveCommunityFromNation : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Community", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.Nation", "Community_Id", "dbo.Community");
            DropForeignKey("dbo.Nation", "CommunityId", "dbo.Community");
            DropIndex("dbo.Community", new[] { "Nation_Id" });
            DropIndex("dbo.Nation", new[] { "Community_Id" });
            DropIndex("dbo.Nation", new[] { "CommunityId" });
            CreateTable(
                "dbo.CommunityNations",
                c => new
                    {
                        Community_Id = c.Int(nullable: false),
                        Nation_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Community_Id, t.Nation_Id })
                .ForeignKey("dbo.Community", t => t.Community_Id, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.Nation_Id, cascadeDelete: true)
                .Index(t => t.Community_Id)
                .Index(t => t.Nation_Id);
            
            DropColumn("dbo.Nation", "Community_Id");
            DropColumn("dbo.Nation", "CommunityId");
            DropColumn("dbo.Community", "Nation_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Community", "Nation_Id", c => c.Int());
            AddColumn("dbo.Nation", "CommunityId", c => c.Int(nullable: false));
            AddColumn("dbo.Nation", "Community_Id", c => c.Int());
            DropForeignKey("dbo.CommunityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.CommunityNations", "Community_Id", "dbo.Community");
            DropIndex("dbo.CommunityNations", new[] { "Nation_Id" });
            DropIndex("dbo.CommunityNations", new[] { "Community_Id" });
            DropTable("dbo.CommunityNations");
            CreateIndex("dbo.Nation", "CommunityId");
            CreateIndex("dbo.Nation", "Community_Id");
            CreateIndex("dbo.Community", "Nation_Id");
            AddForeignKey("dbo.Nation", "CommunityId", "dbo.Community", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Nation", "Community_Id", "dbo.Community", "Id");
            AddForeignKey("dbo.Community", "Nation_Id", "dbo.Nation", "Id");
        }
    }
}
