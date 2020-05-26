namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveNhqc3sAttachments : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Nhqc3sDocumentAnnex", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Nhqc3sDocumentAnnex", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument");
            DropForeignKey("dbo.Nhqc3sDocumentEnclosure", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Nhqc3sDocumentEnclosure", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument");
            DropForeignKey("dbo.Nhqc3sDocumentReference", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Nhqc3sDocumentReference", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument");
            DropIndex("dbo.Nhqc3sDocumentAnnex", "ix_Nhqc3sDocumentAnnex_Nhqc3sDocument_AttachedRevision_unique");
            DropIndex("dbo.Nhqc3sDocumentEnclosure", "ix_Nhqc3sDocumentEnclosure_Nhqc3sDocument_AttachedRevision_unique");
            DropIndex("dbo.Nhqc3sDocumentReference", "ix_Nhqc3sDocumentReference_Nhqc3sDocument_AttachedRevision_unique");
            DropTable("dbo.Nhqc3sDocumentAnnex");
            DropTable("dbo.Nhqc3sDocumentEnclosure");
            DropTable("dbo.Nhqc3sDocumentReference");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Nhqc3sDocumentReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Nhqc3sDocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Nhqc3sDocumentEnclosure",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Nhqc3sDocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Nhqc3sDocumentAnnex",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Nhqc3sDocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Nhqc3sDocumentReference", new[] { "Nhqc3sDocumentId", "AttachedRevisionId" }, unique: true, name: "ix_Nhqc3sDocumentReference_Nhqc3sDocument_AttachedRevision_unique");
            CreateIndex("dbo.Nhqc3sDocumentEnclosure", new[] { "Nhqc3sDocumentId", "AttachedRevisionId" }, unique: true, name: "ix_Nhqc3sDocumentEnclosure_Nhqc3sDocument_AttachedRevision_unique");
            CreateIndex("dbo.Nhqc3sDocumentAnnex", new[] { "Nhqc3sDocumentId", "AttachedRevisionId" }, unique: true, name: "ix_Nhqc3sDocumentAnnex_Nhqc3sDocument_AttachedRevision_unique");
            AddForeignKey("dbo.Nhqc3sDocumentReference", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument", "Id");
            AddForeignKey("dbo.Nhqc3sDocumentReference", "AttachedRevisionId", "dbo.Revision", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Nhqc3sDocumentEnclosure", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument", "Id");
            AddForeignKey("dbo.Nhqc3sDocumentEnclosure", "AttachedRevisionId", "dbo.Revision", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Nhqc3sDocumentAnnex", "Nhqc3sDocumentId", "dbo.Nhqc3sDocument", "Id");
            AddForeignKey("dbo.Nhqc3sDocumentAnnex", "AttachedRevisionId", "dbo.Revision", "Id", cascadeDelete: true);
        }
    }
}
