namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddHomePageModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.HomePage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupId = c.Int(),
                        WelcomeMessageHeader = c.String(),
                        WelcomeMessage = c.String(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId)
                .Index(t => t.GroupId, unique: true, name: "unique_group");
            
            CreateTable(
                "dbo.HomeGroupLinkModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DisplayText = c.String(nullable: false),
                        RedirectLink = c.String(nullable: false),
                        HomeGroupModel_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HomePage", t => t.HomeGroupModel_Id, cascadeDelete: true)
                .Index(t => t.HomeGroupModel_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.HomeGroupLinkModels", "HomeGroupModel_Id", "dbo.HomePage");
            DropForeignKey("dbo.HomePage", "GroupId", "dbo.Group");
            DropIndex("dbo.HomeGroupLinkModels", new[] { "HomeGroupModel_Id" });
            DropIndex("dbo.HomePage", "unique_group");
            DropTable("dbo.HomeGroupLinkModels");
            DropTable("dbo.HomePage");
        }
    }
}
