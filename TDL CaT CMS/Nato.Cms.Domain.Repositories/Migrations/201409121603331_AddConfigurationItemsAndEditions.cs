namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddConfigurationItemsAndEditions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConfigurationItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                        CustodianId = c.Int(nullable: false),
                        GroupId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Nation", t => t.CustodianId, cascadeDelete: true)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .Index(t => t.CustodianId)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.ConfigurationItemEdition",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        ConfigurationItemId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ConfigurationItem", t => t.ConfigurationItemId, cascadeDelete: true)
                .Index(t => t.ConfigurationItemId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "GroupId", "dbo.Group");
            DropForeignKey("dbo.ConfigurationItemEdition", "ConfigurationItemId", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation");
            DropIndex("dbo.ConfigurationItemEdition", new[] { "ConfigurationItemId" });
            DropIndex("dbo.ConfigurationItem", new[] { "GroupId" });
            DropIndex("dbo.ConfigurationItem", new[] { "CustodianId" });
            DropTable("dbo.ConfigurationItemEdition");
            DropTable("dbo.ConfigurationItem");
        }
    }
}
