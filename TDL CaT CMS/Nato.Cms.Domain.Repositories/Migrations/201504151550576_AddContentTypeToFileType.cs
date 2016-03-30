namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddContentTypeToFileType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FileType", "ContentType", c => c.String(nullable: false));
            AlterColumn("dbo.FileType", "Extension", c => c.String(nullable: false));
            AlterColumn("dbo.FileType", "Description", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.FileType", "Description", c => c.String());
            AlterColumn("dbo.FileType", "Extension", c => c.String());
            DropColumn("dbo.FileType", "ContentType");
        }
    }
}
