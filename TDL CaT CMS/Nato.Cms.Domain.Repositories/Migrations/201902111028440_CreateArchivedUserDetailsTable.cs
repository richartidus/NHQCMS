namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateArchivedUserDetailsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ArchivedUserDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LastName = c.String(),
                        FirstName = c.String(),
                        Status = c.Int(nullable: false),
                        SubStatus = c.Int(),
                        Organisation = c.String(),
                        Position = c.String(),
                        Email = c.String(),
                        AdditionalEmail = c.String(),
                        Phone = c.String(),
                        NsnDsn = c.String(),
                        Fax = c.String(),
                        AddressLine1 = c.String(),
                        AddressLine2 = c.String(),
                        AddressLine3 = c.String(),
                        City = c.String(),
                        State = c.String(),
                        ZipCode = c.String(),
                        SuperUser = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        ArchivedUserEntity_Id = c.Int(nullable: false),
                        AssociatedBody_Id = c.Int(),
                        Country_Id = c.Int(),
                        MilitaryService_Id = c.Int(),
                        MultinationalOrganisation_Id = c.Int(),
                        Nationality_Id = c.Int(),
                        NatoAgency_Id = c.Int(),
                        NatoGrade_Id = c.Int(),
                        NatoRankTitle_Id = c.Int(),
                        OfficeSymbol_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.ArchivedUserEntity_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.AssociatedBody_Id)
                .ForeignKey("dbo.Nation", t => t.Country_Id)
                .ForeignKey("dbo.MilitaryService", t => t.MilitaryService_Id)
                .ForeignKey("dbo.MultinationalOrganisation", t => t.MultinationalOrganisation_Id)
                .ForeignKey("dbo.Nation", t => t.Nationality_Id)
                .ForeignKey("dbo.NatoAgency", t => t.NatoAgency_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoGrade_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoRankTitle_Id)
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id)
                .Index(t => t.ArchivedUserEntity_Id)
                .Index(t => t.AssociatedBody_Id)
                .Index(t => t.Country_Id)
                .Index(t => t.MilitaryService_Id)
                .Index(t => t.MultinationalOrganisation_Id)
                .Index(t => t.Nationality_Id)
                .Index(t => t.NatoAgency_Id)
                .Index(t => t.NatoGrade_Id)
                .Index(t => t.NatoRankTitle_Id)
                .Index(t => t.OfficeSymbol_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ArchivedUserDetails", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.ArchivedUserDetails", "NatoRankTitle_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.ArchivedUserDetails", "NatoGrade_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.ArchivedUserDetails", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.ArchivedUserDetails", "Nationality_Id", "dbo.Nation");
            DropForeignKey("dbo.ArchivedUserDetails", "MultinationalOrganisation_Id", "dbo.MultinationalOrganisation");
            DropForeignKey("dbo.ArchivedUserDetails", "MilitaryService_Id", "dbo.MilitaryService");
            DropForeignKey("dbo.ArchivedUserDetails", "Country_Id", "dbo.Nation");
            DropForeignKey("dbo.ArchivedUserDetails", "AssociatedBody_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.ArchivedUserDetails", "ArchivedUserEntity_Id", "dbo.User");
            DropIndex("dbo.ArchivedUserDetails", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "NatoRankTitle_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "NatoGrade_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "NatoAgency_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "Nationality_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "MultinationalOrganisation_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "MilitaryService_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "Country_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "AssociatedBody_Id" });
            DropIndex("dbo.ArchivedUserDetails", new[] { "ArchivedUserEntity_Id" });
            DropTable("dbo.ArchivedUserDetails");
        }
    }
}
