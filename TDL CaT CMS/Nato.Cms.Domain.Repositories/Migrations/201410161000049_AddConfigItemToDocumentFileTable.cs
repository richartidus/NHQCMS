namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddConfigItemToDocumentFileTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "ConfigItemId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentFile", "ConfigItemId");
        }
    }
}
