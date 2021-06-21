namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewUserCustodianToConfigurationItem : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner");
            DropIndex("dbo.ConfigurationItem", new[] { "Custodian_Id" });
            AddColumn("dbo.ConfigurationItem", "CustodianUser_Id", c => c.Int());
            CreateIndex("dbo.ConfigurationItem", "CustodianUser_Id");
            AddForeignKey("dbo.ConfigurationItem", "CustodianUser_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "CustodianUser_Id", "dbo.User");
            DropIndex("dbo.ConfigurationItem", new[] { "CustodianUser_Id" });
            DropColumn("dbo.ConfigurationItem", "CustodianUser_Id");
            CreateIndex("dbo.ConfigurationItem", "Custodian_Id");
            AddForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner", "Id");
        }
    }
}
