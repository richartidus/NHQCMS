namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAc322HeaderFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "CapabilityTeam_Id", c => c.Int());
            AddColumn("dbo.AC322", "SubordinateGroup_Id", c => c.Int());
            CreateIndex("dbo.AC322", "CapabilityTeam_Id");
            CreateIndex("dbo.AC322", "SubordinateGroup_Id");
            AddForeignKey("dbo.AC322", "CapabilityTeam_Id", "dbo.Group", "Id");
            AddForeignKey("dbo.AC322", "SubordinateGroup_Id", "dbo.Group", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "SubordinateGroup_Id", "dbo.Group");
            DropForeignKey("dbo.AC322", "CapabilityTeam_Id", "dbo.Group");
            DropIndex("dbo.AC322", new[] { "SubordinateGroup_Id" });
            DropIndex("dbo.AC322", new[] { "CapabilityTeam_Id" });
            DropColumn("dbo.AC322", "SubordinateGroup_Id");
            DropColumn("dbo.AC322", "CapabilityTeam_Id");
        }
    }
}
