namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FileTypeConstraintsChangeAndDocumentTypeTableNameChange : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.FileTypes", newName: "FileType");
            RenameTable(name: "dbo.DocumentTypes", newName: "DocumentType");
            AddColumn("dbo.FileType", "Extension", c => c.String());
            AddColumn("dbo.FileType", "Description", c => c.String());
            DropColumn("dbo.FileType", "FileExtension");
            DropColumn("dbo.FileType", "TemplateExtension");
            DropColumn("dbo.FileType", "TypeName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.FileType", "TypeName", c => c.String());
            AddColumn("dbo.FileType", "TemplateExtension", c => c.String());
            AddColumn("dbo.FileType", "FileExtension", c => c.String());
            DropColumn("dbo.FileType", "Description");
            DropColumn("dbo.FileType", "Extension");
            RenameTable(name: "dbo.DocumentType", newName: "DocumentTypes");
            RenameTable(name: "dbo.FileType", newName: "FileTypes");
        }
    }
}
