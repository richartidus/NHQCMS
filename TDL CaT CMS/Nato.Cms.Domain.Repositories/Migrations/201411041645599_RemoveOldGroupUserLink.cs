namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveOldGroupUserLink : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UserGroups", "User_Id", "dbo.User");
            DropForeignKey("dbo.UserGroups", "Group_Id", "dbo.Group");
            DropIndex("dbo.UserGroups", new[] { "User_Id" });
            DropIndex("dbo.UserGroups", new[] { "Group_Id" });
            DropTable("dbo.UserGroups");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.UserGroups",
                c => new
                    {
                        User_Id = c.Int(nullable: false),
                        Group_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.User_Id, t.Group_Id });
            
            CreateIndex("dbo.UserGroups", "Group_Id");
            CreateIndex("dbo.UserGroups", "User_Id");
            AddForeignKey("dbo.UserGroups", "Group_Id", "dbo.Group", "Id", cascadeDelete: true);
            AddForeignKey("dbo.UserGroups", "User_Id", "dbo.User", "Id", cascadeDelete: true);
        }
    }
}
