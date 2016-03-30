namespace Nato.Cms.Domain.Repositories.Migrations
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
                        MlNumberId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangeProposalId, cascadeDelete: true)
                .Index(t => t.ChangeProposalId)
                .Index(t => t.MlNumberId, name: "Ml_Number");
            
            CreateTable(
                "dbo.MultiDocumentsDocumentFileLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MlNumberId = c.Int(nullable: false),
                        DocFileId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal");
            DropIndex("dbo.MultiLinkDocuments", "Ml_Number");
            DropIndex("dbo.MultiLinkDocuments", new[] { "ChangeProposalId" });
            DropTable("dbo.MultiDocumentsDocumentFileLink");
            DropTable("dbo.MultiLinkDocuments");
        }
    }
}
