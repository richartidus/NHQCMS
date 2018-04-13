namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAdditionalAccountRole : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.OfficeSymbolNatoBodies", newName: "NatoBodyOfficeSymbols");
            DropPrimaryKey("dbo.NatoBodyOfficeSymbols");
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
            AddPrimaryKey("dbo.NatoBodyOfficeSymbols", new[] { "NatoBody_Id", "OfficeSymbol_Id" });
            CreateIndex("dbo.Account", "AdditionalAccountRole_Id");
            AddForeignKey("dbo.Account", "AdditionalAccountRole_Id", "dbo.AdditionalAccountRole", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AdditionalAccountRole", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Account", "AdditionalAccountRole_Id", "dbo.AdditionalAccountRole");
            DropIndex("dbo.AdditionalAccountRole", new[] { "Id" });
            DropIndex("dbo.Account", new[] { "AdditionalAccountRole_Id" });
            DropPrimaryKey("dbo.NatoBodyOfficeSymbols");
            DropColumn("dbo.Account", "AdditionalAccountRole_Id");
            DropTable("dbo.AdditionalAccountRole");
            AddPrimaryKey("dbo.NatoBodyOfficeSymbols", new[] { "OfficeSymbol_Id", "NatoBody_Id" });
            RenameTable(name: "dbo.NatoBodyOfficeSymbols", newName: "OfficeSymbolNatoBodies");
        }
    }
}
