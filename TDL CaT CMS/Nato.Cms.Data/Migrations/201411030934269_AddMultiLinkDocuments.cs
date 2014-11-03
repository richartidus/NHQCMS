namespace Nato.Cms.Data.Migrations
{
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
                "dbo.MultiLinkDocumentsDocumentFiles",
                c => new
                    {
                        MultiLinkDocuments_Id = c.Int(nullable: false),
                        DocumentFile_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.MultiLinkDocuments_Id, t.DocumentFile_Id })
                .ForeignKey("dbo.MultiLinkDocuments", t => t.MultiLinkDocuments_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentFile", t => t.DocumentFile_Id, cascadeDelete: false)
                .Index(t => t.MultiLinkDocuments_Id)
                .Index(t => t.DocumentFile_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MultiLinkDocumentsDocumentFiles", "DocumentFile_Id", "dbo.DocumentFile");
            DropForeignKey("dbo.MultiLinkDocumentsDocumentFiles", "MultiLinkDocuments_Id", "dbo.MultiLinkDocuments");
            DropForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal");
            DropIndex("dbo.MultiLinkDocumentsDocumentFiles", new[] { "DocumentFile_Id" });
            DropIndex("dbo.MultiLinkDocumentsDocumentFiles", new[] { "MultiLinkDocuments_Id" });
            DropIndex("dbo.MultiLinkDocuments", new[] { "ChangeProposalId" });
            DropTable("dbo.MultiLinkDocumentsDocumentFiles");
            DropTable("dbo.MultiLinkDocuments");
        }
    }
}
