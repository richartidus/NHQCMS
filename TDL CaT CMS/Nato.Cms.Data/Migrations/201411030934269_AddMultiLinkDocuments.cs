namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMultiLinkDocuments : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MultiLinkDocuments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChangeProposalId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangeProposalId, cascadeDelete: true)
                .Index(t => t.ChangeProposalId);
            
            CreateTable(
                "dbo.MultiDocumentsDocumentFileLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MultiDocId = c.Int(nullable: false),
                        DocFileId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MultiLinkDocuments", t => t.MultiDocId, cascadeDelete: true)
                .Index(t => t.MultiDocId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MultiDocumentsDocumentFileLink", "MultiDocId", "dbo.MultiLinkDocuments");
            DropForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal");
            DropIndex("dbo.MultiDocumentsDocumentFileLink", new[] { "MultiDocId" });
            DropIndex("dbo.MultiLinkDocuments", new[] { "ChangeProposalId" });
            DropTable("dbo.MultiDocumentsDocumentFileLink");
            DropTable("dbo.MultiLinkDocuments");
        }
    }
}
