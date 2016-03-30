namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNhqc3sDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Nhqc3sDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Branch_Id = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .ForeignKey("dbo.Branch", t => t.Branch_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.Branch_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Nhqc3sDocument", "Branch_Id", "dbo.Branch");
            DropForeignKey("dbo.Nhqc3sDocument", "Id", "dbo.ImsDocument");
            DropIndex("dbo.Nhqc3sDocument", new[] { "Branch_Id" });
            DropIndex("dbo.Nhqc3sDocument", new[] { "Id" });
            DropTable("dbo.Nhqc3sDocument");
        }
    }
}
