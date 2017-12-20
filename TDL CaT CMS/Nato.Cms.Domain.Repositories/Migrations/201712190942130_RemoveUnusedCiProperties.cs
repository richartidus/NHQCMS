namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveUnusedCiProperties : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ConfigurationItem", "Active");
            DropColumn("dbo.ConfigurationItem", "Dormant");
            DropColumn("dbo.ConfigurationItem", "CiOrder");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ConfigurationItem", "CiOrder", c => c.Int(nullable: false));
            AddColumn("dbo.ConfigurationItem", "Dormant", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItem", "Active", c => c.Boolean(nullable: false));
        }
    }
}
