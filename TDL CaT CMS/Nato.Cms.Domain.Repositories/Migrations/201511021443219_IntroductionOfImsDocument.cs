namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IntroductionOfImsDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ImsDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsDocument", "Id", "dbo.Document");
            DropIndex("dbo.ImsDocument", new[] { "Id" });
            DropTable("dbo.ImsDocument");
        }
    }
}
