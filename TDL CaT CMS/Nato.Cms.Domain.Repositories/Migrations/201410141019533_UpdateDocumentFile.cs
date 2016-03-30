namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDocumentFile : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "Location", c => c.String(nullable: false, maxLength: 400));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentFile", "Location");
        }
    }
}
