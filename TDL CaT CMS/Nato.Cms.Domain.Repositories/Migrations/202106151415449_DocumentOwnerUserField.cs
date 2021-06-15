namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DocumentOwnerUserField : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.CommunityNations", newName: "NationCommunities");
            RenameTable(name: "dbo.ReleasabilityNations", newName: "NationReleasabilities");
            RenameTable(name: "dbo.ReleasabilityCommunities", newName: "CommunityReleasabilities");
            DropPrimaryKey("dbo.NationCommunities");
            DropPrimaryKey("dbo.NationReleasabilities");
            DropPrimaryKey("dbo.CommunityReleasabilities");
            AddColumn("dbo.DocumentOwner", "Owner_Id", c => c.Int());
            AddPrimaryKey("dbo.NationCommunities", new[] { "Nation_Id", "Community_Id" });
            AddPrimaryKey("dbo.NationReleasabilities", new[] { "Nation_Id", "Releasability_Id" });
            AddPrimaryKey("dbo.CommunityReleasabilities", new[] { "Community_Id", "Releasability_Id" });
            CreateIndex("dbo.DocumentOwner", "Owner_Id");
            AddForeignKey("dbo.DocumentOwner", "Owner_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentOwner", "Owner_Id", "dbo.User");
            DropIndex("dbo.DocumentOwner", new[] { "Owner_Id" });
            DropPrimaryKey("dbo.CommunityReleasabilities");
            DropPrimaryKey("dbo.NationReleasabilities");
            DropPrimaryKey("dbo.NationCommunities");
            DropColumn("dbo.DocumentOwner", "Owner_Id");
            AddPrimaryKey("dbo.CommunityReleasabilities", new[] { "Releasability_Id", "Community_Id" });
            AddPrimaryKey("dbo.NationReleasabilities", new[] { "Releasability_Id", "Nation_Id" });
            AddPrimaryKey("dbo.NationCommunities", new[] { "Community_Id", "Nation_Id" });
            RenameTable(name: "dbo.CommunityReleasabilities", newName: "ReleasabilityCommunities");
            RenameTable(name: "dbo.NationReleasabilities", newName: "ReleasabilityNations");
            RenameTable(name: "dbo.NationCommunities", newName: "CommunityNations");
        }
    }
}
