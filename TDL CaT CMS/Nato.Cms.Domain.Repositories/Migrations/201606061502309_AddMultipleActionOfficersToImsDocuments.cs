namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMultipleActionOfficersToImsDocuments : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ImsDocument", "ActionOfficer_Id", "dbo.User");
            DropIndex("dbo.ImsDocument", new[] { "ActionOfficer_Id" });
            CreateTable(
                "dbo.ImsDocumentActionOfficers",
                c => new
                    {
                        ImsDocument_Id = c.Int(nullable: false),
                        ActionOfficer_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.ImsDocument_Id, t.ActionOfficer_Id })
                .ForeignKey("dbo.ImsDocument", t => t.ImsDocument_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.ActionOfficer_Id, cascadeDelete: true)
                .Index(t => t.ImsDocument_Id)
                .Index(t => t.ActionOfficer_Id);
            
            DropColumn("dbo.ImsDocument", "ActionOfficer_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ImsDocument", "ActionOfficer_Id", c => c.Int());
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ActionOfficer_Id", "dbo.User");
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ImsDocument_Id", "dbo.ImsDocument");
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ActionOfficer_Id" });
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ImsDocument_Id" });
            DropTable("dbo.ImsDocumentActionOfficers");
            CreateIndex("dbo.ImsDocument", "ActionOfficer_Id");
            AddForeignKey("dbo.ImsDocument", "ActionOfficer_Id", "dbo.User", "Id");
        }
    }
}
