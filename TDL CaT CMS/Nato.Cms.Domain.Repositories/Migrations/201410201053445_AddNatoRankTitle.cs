namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNatoRankTitle : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.NatoRankTitle",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 5),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.NatoRankTitle", "unique_Name");
            DropTable("dbo.NatoRankTitle");
        }
    }
}
