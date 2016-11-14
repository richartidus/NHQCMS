namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrganisationsToOfficeSymbol : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OfficeSymbolNatoBodies",
                c => new
                    {
                        OfficeSymbol_Id = c.Int(nullable: false),
                        NatoBody_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.OfficeSymbol_Id, t.NatoBody_Id })
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id, cascadeDelete: true)
                .ForeignKey("dbo.NatoBody", t => t.NatoBody_Id, cascadeDelete: true)
                .Index(t => t.OfficeSymbol_Id)
                .Index(t => t.NatoBody_Id);
            
            AddColumn("dbo.OfficeSymbol", "IncludesNhqc3s", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OfficeSymbolNatoBodies", "NatoBody_Id", "dbo.NatoBody");
            DropForeignKey("dbo.OfficeSymbolNatoBodies", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropIndex("dbo.OfficeSymbolNatoBodies", new[] { "NatoBody_Id" });
            DropIndex("dbo.OfficeSymbolNatoBodies", new[] { "OfficeSymbol_Id" });
            DropColumn("dbo.OfficeSymbol", "IncludesNhqc3s");
            DropTable("dbo.OfficeSymbolNatoBodies");
        }
    }
}
