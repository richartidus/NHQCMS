namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImsDocumentAttachments : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Ac322DocumentAnnex", newName: "ImsDocumentAnnex");
            RenameTable(name: "dbo.Ac322DocumentEnclosure", newName: "ImsDocumentEnclosure");
            RenameTable(name: "dbo.Ac322DocumentReference", newName: "ImsDocumentReference");
            RenameColumn(table: "dbo.ImsDocumentAnnex", name: "Ac322DocumentId", newName: "ImsDocumentId");
            RenameColumn(table: "dbo.ImsDocumentEnclosure", name: "Ac322DocumentId", newName: "ImsDocumentId");
            RenameColumn(table: "dbo.ImsDocumentReference", name: "Ac322DocumentId", newName: "ImsDocumentId");
            //RenameColumn(table: "dbo.ImsDocumentAnnex", name: "Nhqc3sDocumentId", newName: "ImsDocumentId");
            //RenameColumn(table: "dbo.ImsDocumentEnclosure", name: "Nhqc3sDocumentId", newName: "ImsDocumentId");
            //RenameColumn(table: "dbo.ImsDocumentReference", name: "Nhqc3sDocumentId", newName: "ImsDocumentId");
            RenameIndex(table: "dbo.ImsDocumentAnnex", name: "ix_Ac322DocumentAnnex_Ac322Document_AttachedRevision_unique", newName: "ix_ImsDocumentAnnex_ImsDocument_AttachedRevision_unique");
            RenameIndex(table: "dbo.ImsDocumentEnclosure", name: "ix_Ac322DocumentEnclosure_Ac322Document_AttachedRevision_unique", newName: "ix_ImsDocumentEnclosure_ImsDocument_AttachedRevision_unique");
            RenameIndex(table: "dbo.ImsDocumentReference", name: "ix_Ac322DocumentReference_Ac322Document_AttachedRevision_unique", newName: "ix_ImsDocumentReference_ImsDocument_AttachedRevision_unique");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ImsDocumentReference", name: "ix_ImsDocumentReference_ImsDocument_AttachedRevision_unique", newName: "ix_Ac322DocumentReference_Ac322Document_AttachedRevision_unique");
            RenameIndex(table: "dbo.ImsDocumentEnclosure", name: "ix_ImsDocumentEnclosure_ImsDocument_AttachedRevision_unique", newName: "ix_Ac322DocumentEnclosure_Ac322Document_AttachedRevision_unique");
            RenameIndex(table: "dbo.ImsDocumentAnnex", name: "ix_ImsDocumentAnnex_ImsDocument_AttachedRevision_unique", newName: "ix_Ac322DocumentAnnex_Ac322Document_AttachedRevision_unique");
            //RenameColumn(table: "dbo.ImsDocumentReference", name: "ImsDocumentId", newName: "Nhqc3sDocumentId");
            //RenameColumn(table: "dbo.ImsDocumentEnclosure", name: "ImsDocumentId", newName: "Nhqc3sDocumentId");
            //RenameColumn(table: "dbo.ImsDocumentAnnex", name: "ImsDocumentId", newName: "Nhqc3sDocumentId");
            RenameColumn(table: "dbo.ImsDocumentReference", name: "ImsDocumentId", newName: "Ac322DocumentId");
            RenameColumn(table: "dbo.ImsDocumentEnclosure", name: "ImsDocumentId", newName: "Ac322DocumentId");
            RenameColumn(table: "dbo.ImsDocumentAnnex", name: "ImsDocumentId", newName: "Ac322DocumentId");
            RenameTable(name: "dbo.ImsDocumentReference", newName: "Ac322DocumentReference");
            RenameTable(name: "dbo.ImsDocumentEnclosure", newName: "Ac322DocumentEnclosure");
            RenameTable(name: "dbo.ImsDocumentAnnex", newName: "Ac322DocumentAnnex");
        }
    }
}
