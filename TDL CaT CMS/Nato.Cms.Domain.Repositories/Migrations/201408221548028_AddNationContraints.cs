namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNationContraints : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Nation", "Name", c => c.String(nullable: false, maxLength: 60));
            AlterColumn("dbo.Nation", "Abbreviation", c => c.String(nullable: false, maxLength: 3));
            AlterColumn("dbo.Nation", "ShortAbbreviation", c => c.String(nullable: false, maxLength: 2));
            CreateIndex("dbo.Nation", "Name", unique: true, name: "unique_Name");
            CreateIndex("dbo.Nation", "Abbreviation", unique: true, name: "unique_Abbreviation");
            CreateIndex("dbo.Nation", "ShortAbbreviation", unique: true, name: "unique_ShortAbbreviation");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Nation", "unique_ShortAbbreviation");
            DropIndex("dbo.Nation", "unique_Abbreviation");
            DropIndex("dbo.Nation", "unique_Name");
            AlterColumn("dbo.Nation", "ShortAbbreviation", c => c.String());
            //AlterColumn("dbo.Nation", "Abbreviation", c => c.String());
            //AlterColumn("dbo.Nation", "Name", c => c.String());
        }
    }
}
