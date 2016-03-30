namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImsHeaderLogo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ImsHeaderLogo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DisplayName = c.String(nullable: false, maxLength: 50),
                        ImsDocumentTypeId = c.Int(nullable: false),
                        ImageFileName = c.String(nullable: false, maxLength: 260),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentType", t => t.ImsDocumentTypeId, cascadeDelete: true)
                .Index(t => new { t.ImsDocumentTypeId, t.DisplayName }, unique: true, name: "ix_displayname_imsdocumenttype_unique")
                .Index(t => t.ImageFileName, unique: true, name: "ix_imagefilename_unique");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsHeaderLogo", "ImsDocumentTypeId", "dbo.DocumentType");
            DropIndex("dbo.ImsHeaderLogo", "ix_imagefilename_unique");
            DropIndex("dbo.ImsHeaderLogo", "ix_displayname_imsdocumenttype_unique");
            DropTable("dbo.ImsHeaderLogo");
        }
    }
}
