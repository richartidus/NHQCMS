namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMcmDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.McmDocument",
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
            DropForeignKey("dbo.McmDocument", "Id", "dbo.ImsDocument");
            DropIndex("dbo.McmDocument", new[] { "Id" });
            DropTable("dbo.McmDocument");
        }
    }
}
