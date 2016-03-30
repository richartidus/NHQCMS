namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupEntity : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Group",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        Parent_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Parent_Id)
                .Index(t => t.Name, unique: true, name: "unique_name")
                .Index(t => t.Parent_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Group", "Parent_Id", "dbo.Group");
            DropIndex("dbo.Group", new[] { "Parent_Id" });
            DropIndex("dbo.Group", "unique_name");
            DropTable("dbo.Group");
        }
    }
}
