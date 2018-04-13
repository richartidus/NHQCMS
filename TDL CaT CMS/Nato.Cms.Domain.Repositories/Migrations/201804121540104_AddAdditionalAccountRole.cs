namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAdditionalAccountRole : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AdditionalAccountRole",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Role = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AdditionalAccountRole", "Id", "dbo.DocumentOwner");
            DropIndex("dbo.AdditionalAccountRole", new[] { "Id" });
            DropTable("dbo.AdditionalAccountRole");
        }
    }
}
