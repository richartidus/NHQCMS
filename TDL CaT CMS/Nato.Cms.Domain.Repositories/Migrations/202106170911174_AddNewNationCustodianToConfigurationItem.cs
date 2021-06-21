namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewNationCustodianToConfigurationItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ConfigurationItem", "CustodianNation_Id", c => c.Int());
            CreateIndex("dbo.ConfigurationItem", "CustodianNation_Id");
            AddForeignKey("dbo.ConfigurationItem", "CustodianNation_Id", "dbo.Nation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "CustodianNation_Id", "dbo.Nation");
            DropIndex("dbo.ConfigurationItem", new[] { "CustodianNation_Id" });
            DropColumn("dbo.ConfigurationItem", "CustodianNation_Id");
        }
    }
}
