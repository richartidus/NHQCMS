namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LinkOfficeSymbolToNatoAgency : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OfficeSymbolNatoAgencies",
                c => new
                    {
                        OfficeSymbol_Id = c.Int(nullable: false),
                        NatoAgency_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.OfficeSymbol_Id, t.NatoAgency_Id })
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id, cascadeDelete: true)
                .ForeignKey("dbo.NatoAgency", t => t.NatoAgency_Id, cascadeDelete: true)
                .Index(t => t.OfficeSymbol_Id)
                .Index(t => t.NatoAgency_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "NatoAgency_Id" });
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "OfficeSymbol_Id" });
            DropTable("dbo.OfficeSymbolNatoAgencies");
        }
    }
}
