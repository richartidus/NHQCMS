namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DataMigrationSetup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ConfigurationItem", "Active", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItem", "Dormant", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItem", "CiOrder", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ConfigurationItem", "CiOrder");
            DropColumn("dbo.ConfigurationItem", "Dormant");
            DropColumn("dbo.ConfigurationItem", "Active");
        }
    }
}
