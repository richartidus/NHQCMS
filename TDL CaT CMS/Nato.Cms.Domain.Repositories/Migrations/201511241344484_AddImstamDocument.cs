namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImstamDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Imstam",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Imstam", "Id", "dbo.ImsDocument");
            DropIndex("dbo.Imstam", new[] { "Id" });
            DropTable("dbo.Imstam");
        }
    }
}
