namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddActionOfficerToImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "ActionOfficer_Id", c => c.Int());
            CreateIndex("dbo.ImsDocument", "ActionOfficer_Id");
            AddForeignKey("dbo.ImsDocument", "ActionOfficer_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsDocument", "ActionOfficer_Id", "dbo.User");
            DropIndex("dbo.ImsDocument", new[] { "ActionOfficer_Id" });
            DropColumn("dbo.ImsDocument", "ActionOfficer_Id");
        }
    }
}
