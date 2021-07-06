namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfigurationItemAddCustodianAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ConfigurationItem", "Custodian_Id", c => c.Int());
            CreateIndex("dbo.ConfigurationItem", "Custodian_Id");
            AddForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.Account");
            DropIndex("dbo.ConfigurationItem", new[] { "Custodian_Id" });
            DropColumn("dbo.ConfigurationItem", "Custodian_Id");
        }
    }
}
