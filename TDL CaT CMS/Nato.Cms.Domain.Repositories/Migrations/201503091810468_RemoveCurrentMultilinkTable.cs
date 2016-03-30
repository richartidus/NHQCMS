namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveCurrentMultilinkTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.MultiLinkDocuments", "Id", "dbo.ChangeProposal");
            DropIndex("dbo.MultiLinkDocuments", new[] { "Id" });
            DropTable("dbo.MultiLinkDocuments");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.MultiLinkDocuments",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        MlNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.MultiLinkDocuments", "Id");
            AddForeignKey("dbo.MultiLinkDocuments", "Id", "dbo.ChangeProposal", "Id");
        }
    }
}
