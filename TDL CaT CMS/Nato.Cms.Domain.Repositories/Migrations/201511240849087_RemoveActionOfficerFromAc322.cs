namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveActionOfficerFromAc322 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AC322", "ActionOfficer_Id", "dbo.User");
            DropIndex("dbo.AC322", new[] { "ActionOfficer_Id" });
            DropColumn("dbo.AC322", "ActionOfficer_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AC322", "ActionOfficer_Id", c => c.Int());
            CreateIndex("dbo.AC322", "ActionOfficer_Id");
            AddForeignKey("dbo.AC322", "ActionOfficer_Id", "dbo.User", "Id");
        }
    }
}
