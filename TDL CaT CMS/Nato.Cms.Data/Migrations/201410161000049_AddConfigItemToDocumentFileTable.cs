namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddConfigItemToDocumentFileTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "ConfigItemId", c => c.Int(nullable: false));
            CreateIndex("dbo.DocumentFile", "ConfigItemId");
            AddForeignKey("dbo.DocumentFile", "ConfigItemId", "dbo.ConfigurationItem", "Id", cascadeDelete: false);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "ConfigItemId", "dbo.ConfigurationItem");
            DropIndex("dbo.DocumentFile", new[] { "ConfigItemId" });
            DropColumn("dbo.DocumentFile", "ConfigItemId");
        }
    }
}
