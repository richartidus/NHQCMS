namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddImswmDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ImswmDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImswmDocument", "Id", "dbo.ImsDocument");
            DropIndex("dbo.ImswmDocument", new[] { "Id" });
            DropTable("dbo.ImswmDocument");
        }
    }
}
