namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Group",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        Group_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Group_Id)
                .Index(t => t.Name, unique: true, name: "unique_name")
                .Index(t => t.Group_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Group", "Group_Id", "dbo.Group");
            DropIndex("dbo.Group", new[] { "Group_Id" });
            DropIndex("dbo.Group", "unique_name");
            DropTable("dbo.Group");
        }
    }
}
