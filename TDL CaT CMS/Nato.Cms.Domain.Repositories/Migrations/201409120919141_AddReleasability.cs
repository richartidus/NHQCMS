namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReleasability : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Releasability",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.ReleasabilityCommunities",
                c => new
                    {
                        Releasability_Id = c.Int(nullable: false),
                        Community_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Releasability_Id, t.Community_Id })
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .ForeignKey("dbo.Community", t => t.Community_Id, cascadeDelete: true)
                .Index(t => t.Releasability_Id)
                .Index(t => t.Community_Id);
            
            CreateTable(
                "dbo.ReleasabilityNations",
                c => new
                    {
                        Releasability_Id = c.Int(nullable: false),
                        Nation_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Releasability_Id, t.Nation_Id })
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.Nation_Id, cascadeDelete: true)
                .Index(t => t.Releasability_Id)
                .Index(t => t.Nation_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.ReleasabilityNations", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.ReleasabilityCommunities", "Community_Id", "dbo.Community");
            DropForeignKey("dbo.ReleasabilityCommunities", "Releasability_Id", "dbo.Releasability");
            DropIndex("dbo.ReleasabilityNations", new[] { "Nation_Id" });
            DropIndex("dbo.ReleasabilityNations", new[] { "Releasability_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Community_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Releasability_Id" });
            DropIndex("dbo.Releasability", "unique_Name");
            DropTable("dbo.ReleasabilityNations");
            DropTable("dbo.ReleasabilityCommunities");
            DropTable("dbo.Releasability");
        }
    }
}
