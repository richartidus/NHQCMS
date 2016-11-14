namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReferencesToAc322 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AC322References",
                c => new
                    {
                        Ac322Document_Id = c.Int(nullable: false),
                        Document_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Ac322Document_Id, t.Document_Id })
                .ForeignKey("dbo.AC322", t => t.Ac322Document_Id)
                .ForeignKey("dbo.Document", t => t.Document_Id)
                .Index(t => t.Ac322Document_Id)
                .Index(t => t.Document_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322References", "Document_Id", "dbo.Document");
            DropForeignKey("dbo.AC322References", "Ac322Document_Id", "dbo.AC322");
            DropIndex("dbo.AC322References", new[] { "Document_Id" });
            DropIndex("dbo.AC322References", new[] { "Ac322Document_Id" });
            DropTable("dbo.AC322References");
        }
    }
}
