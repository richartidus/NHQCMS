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
                        MlNumberId = c.Int(nullable: false),
                        Id = c.Int(nullable: false, identity: true),
                        ChangeProposalId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangeProposalId, cascadeDelete: true)
                .Index(t => t.MlNumberId, name: "Ml_Number")
                .Index(t => t.ChangeProposalId);
            
            CreateTable(
                "dbo.MultiDocumentsDocumentFileLink",
                c => new
                    {
                        MlNumberID = c.Int(nullable: false),
                        Id = c.Int(nullable: false, identity: true),
                        DocFileId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MultiLinkDocuments", t => t.MlNumberID, cascadeDelete: true)
                .Index(t => t.MlNumberID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MultiDocumentsDocumentFileLink", "MlNumberID", "dbo.MultiLinkDocuments");
            DropForeignKey("dbo.MultiLinkDocuments", "ChangeProposalId", "dbo.ChangeProposal");
            DropIndex("dbo.MultiDocumentsDocumentFileLink", new[] { "MlNumberID" });
            DropIndex("dbo.MultiLinkDocuments", new[] { "ChangeProposalId" });
            DropIndex("dbo.MultiLinkDocuments", "Ml_Number");
            DropTable("dbo.MultiDocumentsDocumentFileLink");
            DropTable("dbo.MultiLinkDocuments");
        }
    }
}
