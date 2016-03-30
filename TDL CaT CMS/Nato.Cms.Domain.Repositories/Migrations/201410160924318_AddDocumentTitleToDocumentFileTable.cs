namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentTitleToDocumentFileTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "Title", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentFile", "Title");
        }
    }
}
