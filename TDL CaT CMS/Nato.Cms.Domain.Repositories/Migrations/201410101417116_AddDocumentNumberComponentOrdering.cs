namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentNumberComponentOrdering : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentNumberComponentOrdering",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.String(nullable: false, maxLength: 250),
                        DocTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentType", t => t.DocTypeId, cascadeDelete: true)
                .Index(t => t.Order, unique: true, name: "unique_Order")
                .Index(t => t.DocTypeId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentNumberComponentOrdering", "DocTypeId", "dbo.DocumentType");
            DropIndex("dbo.DocumentNumberComponentOrdering", new[] { "DocTypeId" });
            DropIndex("dbo.DocumentNumberComponentOrdering", "unique_Order");
            DropTable("dbo.DocumentNumberComponentOrdering");
        }
    }
}
