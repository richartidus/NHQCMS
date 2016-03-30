namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOfficeSymbol : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OfficeSymbol",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 25),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.OfficeSymbol", "unique_Name");
            DropTable("dbo.OfficeSymbol");
        }
    }
}
