namespace Nato.Cms.Data.Migrations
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
                        DocType = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Order, unique: true, name: "unique_Order");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.DocumentNumberComponentOrdering", "unique_Order");
            DropTable("dbo.DocumentNumberComponentOrdering");
        }
    }
}
