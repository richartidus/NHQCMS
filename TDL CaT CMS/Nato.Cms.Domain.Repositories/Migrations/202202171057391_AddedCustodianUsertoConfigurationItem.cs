namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedCustodianUsertoConfigurationItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Revision", "Title", c => c.String());
            AddColumn("dbo.ConfigurationItem", "Custodian_Id", c => c.Int());
            AddColumn("dbo.ConfigurationItemEdition", "Status", c => c.Int(nullable: false));
            CreateIndex("dbo.ConfigurationItem", "Custodian_Id");
            AddForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.User");
            DropIndex("dbo.ConfigurationItem", new[] { "Custodian_Id" });
            DropColumn("dbo.ConfigurationItemEdition", "Status");
            DropColumn("dbo.ConfigurationItem", "Custodian_Id");
            DropColumn("dbo.Revision", "Title");
        }
    }
}
