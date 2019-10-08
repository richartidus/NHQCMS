namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAc322DocumentMultiRef : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ac322DocumentMultiRef",
                c => new
                    {
                        Ac322DocumentId = c.Int(nullable: false),
                        MultiRefId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Ac322DocumentId, t.MultiRefId })
                .ForeignKey("dbo.Ac322Document", t => t.Ac322DocumentId, cascadeDelete: true)
                .ForeignKey("dbo.Group", t => t.MultiRefId, cascadeDelete: true)
                .Index(t => t.Ac322DocumentId)
                .Index(t => t.MultiRefId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ac322DocumentMultiRef", "MultiRefId", "dbo.Group");
            DropForeignKey("dbo.Ac322DocumentMultiRef", "Ac322DocumentId", "dbo.Ac322Document");
            DropIndex("dbo.Ac322DocumentMultiRef", new[] { "MultiRefId" });
            DropIndex("dbo.Ac322DocumentMultiRef", new[] { "Ac322DocumentId" });
            DropTable("dbo.Ac322DocumentMultiRef");
        }
    }
}
