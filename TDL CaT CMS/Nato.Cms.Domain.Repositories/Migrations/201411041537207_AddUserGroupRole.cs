namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserGroupRole : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserGroupRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Role = c.Int(nullable: false),
                        Group_Id = c.Int(),
                        User_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Group_Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .Index(t => t.Group_Id)
                .Index(t => t.User_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserGroupRole", "User_Id", "dbo.User");
            DropForeignKey("dbo.UserGroupRole", "Group_Id", "dbo.Group");
            DropIndex("dbo.UserGroupRole", new[] { "User_Id" });
            DropIndex("dbo.UserGroupRole", new[] { "Group_Id" });
            DropTable("dbo.UserGroupRole");
        }
    }
}
