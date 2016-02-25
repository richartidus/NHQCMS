namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMilitaryService : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MilitaryService",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Abbreviation = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "ix_militaryService_name_unique")
                .Index(t => t.Abbreviation, unique: true, name: "ix_militaryService_abbreviation_unique");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.MilitaryService", "ix_militaryService_abbreviation_unique");
            DropIndex("dbo.MilitaryService", "ix_militaryService_name_unique");
            DropTable("dbo.MilitaryService");
        }
    }
}
