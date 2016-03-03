namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMilitaryServiceAbbreviationValidation : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.MilitaryService", "Abbreviation", c => c.String(nullable: false, maxLength: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.MilitaryService", "Abbreviation", c => c.String(nullable: false));
        }
    }
}
