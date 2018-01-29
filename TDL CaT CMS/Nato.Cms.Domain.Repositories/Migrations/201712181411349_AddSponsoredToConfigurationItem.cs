namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSponsoredToConfigurationItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ConfigurationItem", "Sponsored", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ConfigurationItem", "Sponsored");
        }
    }
}
