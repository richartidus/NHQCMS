namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DocumentDomainModelChanges : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentType", "DocNumberOrderId", "dbo.DocumentNumberComponentOrdering");
            DropForeignKey("dbo.DocumentType", "FileTypeId", "dbo.FileTypes");
            DropForeignKey("dbo.Document", "FK_dbo.Document_dbo.DocumentType_DocTypeId");
            DropForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.Revision", "DocumentId", "dbo.Document");
            DropForeignKey("dbo.Revision", "FileId", "dbo.File");
            DropForeignKey("dbo.Document", "OriginatorId", "dbo.DocumentOwner");
            DropForeignKey("dbo.References", "FK_dbo.References_dbo.DocumentType_DocumentTypeId");
            DropForeignKey("dbo.ReportReference", "FK_dbo.ReportReference_dbo.DocumentType_DocumentTypeId");
            DropIndex("dbo.DocumentType", "unique_Name");
            DropIndex("dbo.DocumentType", "unique_Abbreviation");
            DropIndex("dbo.DocumentType", new[] { "FileTypeId" });
            DropIndex("dbo.DocumentType", new[] { "DocNumberOrderId" });
            DropIndex("dbo.Document", new[] { "DocumentTypeId" });
            DropIndex("dbo.Document", new[] { "OriginatorId" });
            DropIndex("dbo.Revision", new[] { "FileId" });
            DropIndex("dbo.Revision", new[] { "DocumentId" });
            DropIndex("dbo.References", new[] { "DocumentTypeId" });
            RenameColumn(table: "dbo.Revision", name: "DocumentId", newName: "Document_Id");
            RenameColumn(table: "dbo.Revision", name: "ClassificationId", newName: "Classification_Id");
            RenameColumn(table: "dbo.Revision", name: "FileId", newName: "File_Id");
            RenameColumn(table: "dbo.Revision", name: "MeetingId", newName: "Meeting_Id");
            RenameColumn(table: "dbo.Revision", name: "ReleasabilityId", newName: "Releasability_Id");
            RenameColumn(table: "dbo.ChangeProposal", name: "ConfigurationItemId", newName: "ConfigurationItem_Id");
            RenameColumn(table: "dbo.CommentSheet", name: "ChangeProposalId", newName: "ChangeProposal_Id");
            RenameColumn(table: "dbo.Document", name: "OriginatorId", newName: "Originator_Id");
            RenameIndex(table: "dbo.Revision", name: "IX_ClassificationId", newName: "IX_Classification_Id");
            RenameIndex(table: "dbo.Revision", name: "IX_MeetingId", newName: "IX_Meeting_Id");
            RenameIndex(table: "dbo.Revision", name: "IX_ReleasabilityId", newName: "IX_Releasability_Id");
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ConfigurationItemId", newName: "IX_ConfigurationItem_Id");
            RenameIndex(table: "dbo.CommentSheet", name: "IX_ChangeProposalId", newName: "IX_ChangeProposal_Id");
            AddColumn("dbo.Document", "Title", c => c.String());
            AddColumn("dbo.ChangeProposal", "TargetEdition_Id", c => c.Int());
            AlterColumn("dbo.Document", "Originator_Id", c => c.Int());
            AlterColumn("dbo.Revision", "File_Id", c => c.Int());
            AlterColumn("dbo.Revision", "Document_Id", c => c.Int());
            CreateIndex("dbo.Document", "Originator_Id");
            CreateIndex("dbo.Revision", "File_Id");
            CreateIndex("dbo.Revision", "Document_Id");
            CreateIndex("dbo.ChangeProposal", "TargetEdition_Id");
            AddForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition", "Id");
            AddForeignKey("dbo.Revision", "Document_Id", "dbo.Document", "Id");
            AddForeignKey("dbo.Revision", "File_Id", "dbo.File", "Id");
            AddForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner", "Id");
            DropColumn("dbo.Document", "DocumentTypeId");
            DropColumn("dbo.CommentSheet", "Linkable");
            DropColumn("dbo.Revision", "Title");
            DropColumn("dbo.References", "DocumentTypeId");
            DropTable("dbo.DocumentType");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.DocumentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 250),
                        Abbreviation = c.String(nullable: false, maxLength: 3),
                        Title = c.String(),
                        FileTypeId = c.Int(nullable: false),
                        Tags = c.String(),
                        DocNumberOrderId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.References", "DocumentTypeId", c => c.Int(nullable: false));
            AddColumn("dbo.Revision", "Title", c => c.String(nullable: false));
            AddColumn("dbo.CommentSheet", "Linkable", c => c.Boolean(nullable: false));
            AddColumn("dbo.Document", "DocumentTypeId", c => c.Int(nullable: false));
            DropForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Revision", "File_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "Document_Id", "dbo.Document");
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            DropIndex("dbo.Revision", new[] { "Document_Id" });
            DropIndex("dbo.Revision", new[] { "File_Id" });
            DropIndex("dbo.Document", new[] { "Originator_Id" });
            AlterColumn("dbo.Revision", "Document_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.Revision", "File_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.Document", "Originator_Id", c => c.Int(nullable: false));
            DropColumn("dbo.ChangeProposal", "TargetEdition_Id");
            DropColumn("dbo.Document", "Title");
            RenameIndex(table: "dbo.CommentSheet", name: "IX_ChangeProposal_Id", newName: "IX_ChangeProposalId");
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ConfigurationItem_Id", newName: "IX_ConfigurationItemId");
            RenameIndex(table: "dbo.Revision", name: "IX_Releasability_Id", newName: "IX_ReleasabilityId");
            RenameIndex(table: "dbo.Revision", name: "IX_Meeting_Id", newName: "IX_MeetingId");
            RenameIndex(table: "dbo.Revision", name: "IX_Classification_Id", newName: "IX_ClassificationId");
            RenameColumn(table: "dbo.Document", name: "Originator_Id", newName: "OriginatorId");
            RenameColumn(table: "dbo.CommentSheet", name: "ChangeProposal_Id", newName: "ChangeProposalId");
            RenameColumn(table: "dbo.ChangeProposal", name: "ConfigurationItem_Id", newName: "ConfigurationItemId");
            RenameColumn(table: "dbo.Revision", name: "Releasability_Id", newName: "ReleasabilityId");
            RenameColumn(table: "dbo.Revision", name: "Meeting_Id", newName: "MeetingId");
            RenameColumn(table: "dbo.Revision", name: "File_Id", newName: "FileId");
            RenameColumn(table: "dbo.Revision", name: "Classification_Id", newName: "ClassificationId");
            RenameColumn(table: "dbo.Revision", name: "Document_Id", newName: "DocumentId");
            CreateIndex("dbo.References", "DocumentTypeId");
            CreateIndex("dbo.Revision", "DocumentId");
            CreateIndex("dbo.Revision", "FileId");
            CreateIndex("dbo.Document", "OriginatorId");
            CreateIndex("dbo.Document", "DocumentTypeId");
            CreateIndex("dbo.DocumentType", "DocNumberOrderId");
            CreateIndex("dbo.DocumentType", "FileTypeId");
            CreateIndex("dbo.DocumentType", "Abbreviation", unique: true, name: "unique_Abbreviation");
            CreateIndex("dbo.DocumentType", "Name", unique: true, name: "unique_Name");
            AddForeignKey("dbo.Document", "OriginatorId", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Revision", "FileId", "dbo.File", "Id");
            AddForeignKey("dbo.Revision", "DocumentId", "dbo.Document", "Id", cascadeDelete: true);
            AddForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Document", "DocumentTypeId", "dbo.DocumentType", "Id",name:"FK_dbo.Document_dbo.DocumentType_DocTypeId", cascadeDelete: true);
            AddForeignKey("dbo.DocumentType", "FileTypeId", "dbo.FileTypes", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentType", "DocNumberOrderId", "dbo.DocumentNumberComponentOrdering", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportReference", "DocumentTypeId", "dbo.DocumentType", "Id");
        }
    }
}
