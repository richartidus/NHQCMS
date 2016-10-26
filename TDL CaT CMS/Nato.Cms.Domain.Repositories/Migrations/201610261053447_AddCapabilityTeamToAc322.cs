namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCapabilityTeamToAc322 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "CapabilityTeam_Id", c => c.Int());
            CreateIndex("dbo.AC322", "CapabilityTeam_Id");
            AddForeignKey("dbo.AC322", "CapabilityTeam_Id", "dbo.Group", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "CapabilityTeam_Id", "dbo.Group");
            DropIndex("dbo.AC322", new[] { "CapabilityTeam_Id" });
            DropColumn("dbo.AC322", "CapabilityTeam_Id");
        }
    }
}
