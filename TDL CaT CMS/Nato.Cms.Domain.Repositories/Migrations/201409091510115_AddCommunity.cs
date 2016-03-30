namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCommunity : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Community",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Community", "unique_Name");
            DropTable("dbo.Community");
        }
    }
}
