namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDistributionList : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DistributionList",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.DistributionListUsers",
                c => new
                    {
                        DistributionList_Id = c.Int(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.DistributionList_Id, t.User_Id })
                .ForeignKey("dbo.DistributionList", t => t.DistributionList_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .Index(t => t.DistributionList_Id)
                .Index(t => t.User_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DistributionListUsers", "User_Id", "dbo.User");
            DropForeignKey("dbo.DistributionListUsers", "DistributionList_Id", "dbo.DistributionList");
            DropIndex("dbo.DistributionListUsers", new[] { "User_Id" });
            DropIndex("dbo.DistributionListUsers", new[] { "DistributionList_Id" });
            DropIndex("dbo.DistributionList", "unique_Name");
            DropTable("dbo.DistributionListUsers");
            DropTable("dbo.DistributionList");
        }
    }
}
