namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMultinationalOrganisationToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "MultinationalOrganisation_Id", c => c.Int());
            CreateIndex("dbo.User", "MultinationalOrganisation_Id");
            AddForeignKey("dbo.User", "MultinationalOrganisation_Id", "dbo.MultinationalOrganisation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "MultinationalOrganisation_Id", "dbo.MultinationalOrganisation");
            DropIndex("dbo.User", new[] { "MultinationalOrganisation_Id" });
            DropColumn("dbo.User", "MultinationalOrganisation_Id");
        }
    }
}
