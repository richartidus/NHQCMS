namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DocumentType : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 250),
                        Abbreviation = c.String(nullable: false, maxLength: 3),
                        Title = c.String(),
                        Tags = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name")
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.DocumentType", "unique_Abbreviation");
            DropIndex("dbo.DocumentType", "unique_Name");
            DropTable("dbo.DocumentType");
        }
    }
}
