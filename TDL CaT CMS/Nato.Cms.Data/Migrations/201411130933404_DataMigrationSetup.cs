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
            AddColumn("dbo.ConfigurationItemEdition", "Active", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItemEdition", "CurrentBaseline", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItemEdition", "StatusOrder", c => c.Int(nullable: false));
            AddColumn("dbo.Movement", "Active", c => c.Boolean(nullable: false));
            AddColumn("dbo.Movement", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Movement", "AllowVote", c => c.Boolean(nullable: false));
            AlterColumn("dbo.CommentSheet", "Status", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.CommentSheet", "Status", c => c.Int(nullable: false));
            DropColumn("dbo.Movement", "AllowVote");
            DropColumn("dbo.Movement", "Order");
            DropColumn("dbo.Movement", "Active");
            DropColumn("dbo.ConfigurationItemEdition", "StatusOrder");
            DropColumn("dbo.ConfigurationItemEdition", "CurrentBaseline");
            DropColumn("dbo.ConfigurationItemEdition", "Active");
            DropColumn("dbo.ConfigurationItem", "CiOrder");
            DropColumn("dbo.ConfigurationItem", "Dormant");
            DropColumn("dbo.ConfigurationItem", "Active");
        }
    }
}
