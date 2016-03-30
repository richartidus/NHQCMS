namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCommunityOwnerToAc322Document : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "Owner_Id", c => c.Int());
            CreateIndex("dbo.AC322", "Owner_Id");
            AddForeignKey("dbo.AC322", "Owner_Id", "dbo.Community", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "Owner_Id", "dbo.Community");
            DropIndex("dbo.AC322", new[] { "Owner_Id" });
            DropColumn("dbo.AC322", "Owner_Id");
        }
    }
}
