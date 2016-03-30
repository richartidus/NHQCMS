namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NationDocumentPermissions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FileTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FileExtension = c.String(),
                        TemplateExtension = c.String(),
                        TypeName = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.DocumentType", "FileTypeId", c => c.Int(nullable: false));
            AddColumn("dbo.DocumentFile", "NationId", c => c.Int(nullable: false));
            CreateIndex("dbo.DocumentType", "FileTypeId");
            AddForeignKey("dbo.DocumentType", "FileTypeId", "dbo.FileTypes", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentType", "FileTypeId", "dbo.FileTypes");
            DropIndex("dbo.DocumentType", new[] { "FileTypeId" });
            DropColumn("dbo.DocumentFile", "NationId");
            DropColumn("dbo.DocumentType", "FileTypeId");
            DropTable("dbo.FileTypes");
        }
    }
}
