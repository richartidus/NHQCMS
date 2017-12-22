namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMultinationalOrganisationDocumentOwner : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MultinationalOrganisation",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MultinationalOrganisation", "Id", "dbo.DocumentOwner");
            DropIndex("dbo.MultinationalOrganisation", new[] { "Id" });
            DropTable("dbo.MultinationalOrganisation");
        }
    }
}
