namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMilitaryServiceValidation : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.MilitaryService", "Name", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.MilitaryService", "Abbreviation", c => c.String(nullable: false, maxLength: 2));
            CreateIndex("dbo.MilitaryService", "Name", unique: true, name: "unique_Name");
            CreateIndex("dbo.MilitaryService", "Abbreviation", unique: true, name: "unique_Abbreviation");
        }
        
        public override void Down()
        {
            DropIndex("dbo.MilitaryService", "unique_Abbreviation");
            DropIndex("dbo.MilitaryService", "unique_Name");
            AlterColumn("dbo.MilitaryService", "Abbreviation", c => c.String(nullable: false));
            AlterColumn("dbo.MilitaryService", "Name", c => c.String(nullable: false));
        }
    }
}
