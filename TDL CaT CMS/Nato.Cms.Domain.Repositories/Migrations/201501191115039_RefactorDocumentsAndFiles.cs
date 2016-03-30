using Nato.Cms.Domain.Repositories.Migrations.Operation;

namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorDocumentsAndFiles : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentFile", "AuthorId", "dbo.User");
            DropForeignKey("dbo.DocumentFile", "ClassificationId", "dbo.Classification");
            DropForeignKey("dbo.DocumentFile", "DocTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.DocumentFile", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.DocumentFile", "ReleasabilityId", "dbo.Releasability");
            DropForeignKey("dbo.ChangeProposal", "DocFileId", "dbo.DocumentFile");
            DropForeignKey("dbo.RevisionHistory", "ThisDocumentId", "dbo.DocumentFile");
            DropForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal");
            DropForeignKey("dbo.MovementHistory", "ChangePropId", "dbo.ChangeProposal");
            DropForeignKey("dbo.CommentSheet", "ChangePropId", "dbo.ChangeProposal");
            DropForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.DocumentFile");
            DropIndex("dbo.DocumentFile", "unique_Name");
            DropIndex("dbo.DocumentFile", new[] { "ClassificationId" });
            DropIndex("dbo.DocumentFile", new[] { "ReleasabilityId" });
            DropIndex("dbo.DocumentFile", new[] { "DocTypeId" });
            DropIndex("dbo.DocumentFile", new[] { "MeetingId" });
            DropIndex("dbo.DocumentFile", new[] { "AuthorId" });
            DropIndex("dbo.ChangeProposal", "unique_DocFileId");
            DropIndex("dbo.RevisionHistory", new[] { "ThisDocumentId" });
            DropIndex("dbo.MultiLinkDocuments", new[] { "ChangeProposalId" });
            DropIndex("dbo.MultiLinkDocuments", "Ml_Number");
            DropTable("dbo.DocumentFile");
            DropTable("dbo.ChangeProposal");
            DropTable("dbo.RevisionHistory");
            DropTable("dbo.MultiLinkDocuments");
            DropTable("dbo.MultiDocumentsDocumentFileLink");

            this.ChangeIdentity(IdentityChange.SwitchIdentityOff, "dbo.CommentSheet", "Id");

            CreateTable(
                "dbo.Document",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocTypeId = c.Int(nullable: false),
                        OriginatorId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentType", t => t.DocTypeId, cascadeDelete: true)
                .ForeignKey("dbo.ParticipatingEntity", t => t.OriginatorId, cascadeDelete: true)
                .Index(t => t.DocTypeId)
                .Index(t => t.OriginatorId);
            
            CreateTable(
                "dbo.FileBase",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        UploadedDate = c.DateTime(nullable: false),
                        AcceptedDate = c.DateTime(nullable: false),
                        Status = c.Byte(nullable: false),
                        CurrentFileTypeId = c.Int(nullable: false),
                        AuthorId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.AuthorId, cascadeDelete: true)
                .ForeignKey("dbo.FileTypes", t => t.CurrentFileTypeId, cascadeDelete: true)
                .Index(t => t.CurrentFileTypeId)
                .Index(t => t.AuthorId);
            
            CreateTable(
                "dbo.ChangeProposal",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ConfigItemId = c.Int(nullable: false),
                        ChangeProposalNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .ForeignKey("dbo.ConfigurationItem", t => t.ConfigItemId, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.ConfigItemId);
            
            CreateTable(
                "dbo.MultiLinkDocuments",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        MlNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.FileRevision",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Title = c.String(nullable: false),
                        ClassificationId = c.Int(nullable: false),
                        ReleasabilityId = c.Int(nullable: false),
                        RevisionNumber = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        DocumentId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FileBase", t => t.Id)
                .ForeignKey("dbo.Classification", t => t.ClassificationId, cascadeDelete: true)
                .ForeignKey("dbo.Releasability", t => t.ReleasabilityId, cascadeDelete: true)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .ForeignKey("dbo.Document", t => t.DocumentId, cascadeDelete: false)
                .Index(t => t.Id)
                .Index(t => t.ClassificationId)
                .Index(t => t.ReleasabilityId)
                .Index(t => t.MeetingId)
                .Index(t => t.DocumentId);
            
            AddColumn("dbo.CommentSheet", "Linkable", c => c.Boolean(nullable: false));
            AlterColumn("dbo.CommentSheet", "Id", c => c.Int(nullable: false));
            AddForeignKey("dbo.CommentSheet", "Id", "dbo.Document", "Id");
            AddForeignKey("dbo.MovementHistory", "ChangePropId", "dbo.ChangeProposal", "Id");
            AddForeignKey("dbo.CommentSheet", "ChangePropId", "dbo.ChangeProposal", "Id");
            DropColumn("dbo.CommentSheet", "MeetingId");
            DropColumn("dbo.CommentSheet", "NationId");
            DropColumn("dbo.CommentSheet", "DocId");
            DropColumn("dbo.CommentSheet", "Status");
            DropColumn("dbo.CommentSheet", "AcceptedDate");
            DropColumn("dbo.CommentSheet", "Archived");
        }
        
        public override void Down()
        {

            DropForeignKey("dbo.CommentSheet", "ChangePropId", "dbo.ChangeProposal");
            DropForeignKey("dbo.MovementHistory", "ChangePropId", "dbo.ChangeProposal");
            DropForeignKey("dbo.MultiLinkDocuments", "Id", "dbo.ChangeProposal");
            DropForeignKey("dbo.CommentSheet", "Id", "dbo.Document");
            DropForeignKey("dbo.ChangeProposal", "ConfigItemId", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ChangeProposal", "Id", "dbo.Document");
            DropForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.Document");
            DropForeignKey("dbo.FileRevision", "DocumentId", "dbo.Document");
            DropForeignKey("dbo.Document", "FK_dbo.Document_dbo.DocumentType_DocTypeId");
            DropForeignKey("dbo.Document", "FK_dbo.Document_dbo.ParticipatingEntity_OriginatorId");
            DropIndex("dbo.MultiLinkDocuments", new[] { "Id" });
            DropIndex("dbo.CommentSheet", new[] { "Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ConfigItemId" });
            DropIndex("dbo.ChangeProposal", new[] { "Id" });
            DropIndex("dbo.Document", new[] { "OriginatorId" });
            DropIndex("dbo.Document", new[] { "DocTypeId" });
            AlterColumn("dbo.CommentSheet", "Id", c => c.Int(nullable: false, identity: true));
            //DropColumn("dbo.CommentSheet", "CommentSheetNumber");
            DropTable("dbo.FileRevision");
            DropTable("dbo.MultiLinkDocuments");
            DropTable("dbo.ChangeProposal");
            DropTable("dbo.FileBase");
            DropTable("dbo.Document");

            this.ChangeIdentity(IdentityChange.SwitchIdentityOn, "dbo.CommentSheet", "Id");

            CreateTable(
                "dbo.MultiDocumentsDocumentFileLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MlNumberId = c.Int(nullable: false),
                        DocFileId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MultiLinkDocuments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChangeProposalId = c.Int(nullable: false),
                        MlNumberId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RevisionHistory",
                c => new
                    {
                        ThisDocumentId = c.Int(nullable: false),
                        Id = c.Int(nullable: false, identity: true),
                        OriginalDocumentId = c.Int(nullable: false),
                        RevisionDate = c.DateTime(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Revision = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ChangeProposal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocFileId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DocumentFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 400),
                        Title = c.String(),
                        UploadedTime = c.DateTime(nullable: false),
                        AcceptedTime = c.DateTime(nullable: false),
                        ClassificationId = c.Int(nullable: false),
                        ReleasabilityId = c.Int(nullable: false),
                        Status = c.Byte(nullable: false),
                        ConfigItemId = c.Int(nullable: false),
                        DLCPNumber = c.Int(),
                        DocTypeId = c.Int(nullable: false),
                        RevisionNumber = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        CurrentFileTypeId = c.Int(nullable: false),
                        AuthorId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.CommentSheet", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.CommentSheet", "AcceptedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.CommentSheet", "Status", c => c.Boolean(nullable: false));
            AddColumn("dbo.CommentSheet", "DocId", c => c.Int(nullable: false));
            AddColumn("dbo.CommentSheet", "NationId", c => c.Int(nullable: false));
            AddColumn("dbo.CommentSheet", "MeetingId", c => c.Int(nullable: false));
            CreateIndex("dbo.MultiLinkDocuments", "MlNumberId", name: "Ml_Number");
            CreateIndex("dbo.MultiLinkDocuments", "ChangeProposalId");
            CreateIndex("dbo.RevisionHistory", "ThisDocumentId");
            CreateIndex("dbo.ChangeProposal", "DocFileId", unique: true, name: "unique_DocFileId");
            CreateIndex("dbo.DocumentFile", "AuthorId");
            CreateIndex("dbo.DocumentFile", "MeetingId");
            CreateIndex("dbo.DocumentFile", "DocTypeId");
            CreateIndex("dbo.DocumentFile", "ReleasabilityId");
            CreateIndex("dbo.DocumentFile", "ClassificationId");
            CreateIndex("dbo.DocumentFile", "Name", unique: true, name: "unique_Name");
            AddForeignKey("dbo.CommentSheet", "ChangePropId", "dbo.ChangeProposal", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MovementHistory", "ChangePropId", "dbo.ChangeProposal", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RevisionHistory", "ThisDocumentId", "dbo.DocumentFile", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ChangeProposal", "DocFileId", "dbo.DocumentFile", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "ReleasabilityId", "dbo.Releasability", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "DocTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "ClassificationId", "dbo.Classification", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "AuthorId", "dbo.User", "Id");
            AddForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.DocumentFile");
        }
    }
}
