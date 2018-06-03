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
            
            AddColumn("dbo.Account", "AdditionalAccountRole_Id", c => c.Int());
            CreateIndex("dbo.Account", "AdditionalAccountRole_Id");
            AddForeignKey("dbo.Account", "AdditionalAccountRole_Id", "dbo.AdditionalAccountRole", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AdditionalAccountRole", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Account", "AdditionalAccountRole_Id", "dbo.AdditionalAccountRole");
            DropIndex("dbo.AdditionalAccountRole", new[] { "Id" });
            DropIndex("dbo.Account", new[] { "AdditionalAccountRole_Id" });
            DropColumn("dbo.Account", "AdditionalAccountRole_Id");
            DropTable("dbo.AdditionalAccountRole");
        }
    }
}
