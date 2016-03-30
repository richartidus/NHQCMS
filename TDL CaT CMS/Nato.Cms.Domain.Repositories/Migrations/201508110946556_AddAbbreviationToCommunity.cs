namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAbbreviationToCommunity : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Community", "Abbreviation", c => c.String(nullable: false, maxLength: 8));
            CreateIndex("dbo.Community", "Abbreviation", unique: true, name: "unique_Abbreviation");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Community", "unique_Abbreviation");
            DropColumn("dbo.Community", "Abbreviation");
        }
    }
}
