namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddAc322DocumentAnnex : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Ac322DocumentReference", name: "ReferencedRevisionId", newName: "AttachedRevisionId");
            RenameIndex(table: "dbo.Ac322DocumentReference", name: "ix_Ac322DocumentReference_Ac322Document_ReferencedRevision_unique", newName: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            CreateTable(
                "dbo.Ac322DocumentAnnex",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Ac322DocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AC322", t => t.Ac322DocumentId)
                .ForeignKey("dbo.Revision", t => t.AttachedRevisionId, cascadeDelete: true)
                .Index(t => new { t.Ac322DocumentId, t.AttachedRevisionId }, unique: true, name: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");

        }

        public override void Down()
        {
            DropForeignKey("dbo.Ac322DocumentAnnex", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Ac322DocumentAnnex", "Ac322DocumentId", "dbo.AC322");
            DropIndex("dbo.Ac322DocumentAnnex", "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            DropTable("dbo.Ac322DocumentAnnex");
            RenameIndex(table: "dbo.Ac322DocumentReference", name: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique", newName: "ix_Ac322DocumentReference_Ac322Document_ReferencedRevision_unique");
            RenameColumn(table: "dbo.Ac322DocumentReference", name: "AttachedRevisionId", newName: "ReferencedRevisionId");
        }
    }
}
