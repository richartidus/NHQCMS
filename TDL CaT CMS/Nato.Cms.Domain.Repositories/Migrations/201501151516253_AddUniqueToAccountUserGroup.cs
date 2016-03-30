namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUniqueToAccountUserGroup : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Account", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.Account", "User_Id", "dbo.User");
            DropIndex("dbo.Account", new[] { "Group_Id" });
            DropIndex("dbo.Account", new[] { "User_Id" });
            RenameColumn(table: "dbo.Account", name: "Group_Id", newName: "GroupId");
            RenameColumn(table: "dbo.Account", name: "User_Id", newName: "UserId");
            AlterColumn("dbo.Account", "GroupId", c => c.Int(nullable: false));
            AlterColumn("dbo.Account", "UserId", c => c.Int(nullable: false));
            CreateIndex("dbo.Account", new[] { "UserId", "GroupId" }, unique: true, name: "ix_account_user_group_unique");
            AddForeignKey("dbo.Account", "GroupId", "dbo.Group", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Account", "UserId", "dbo.User", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Account", "UserId", "dbo.User");
            DropForeignKey("dbo.Account", "GroupId", "dbo.Group");
            DropIndex("dbo.Account", "ix_account_user_group_unique");
            AlterColumn("dbo.Account", "UserId", c => c.Int());
            AlterColumn("dbo.Account", "GroupId", c => c.Int());
            RenameColumn(table: "dbo.Account", name: "UserId", newName: "User_Id");
            RenameColumn(table: "dbo.Account", name: "GroupId", newName: "Group_Id");
            CreateIndex("dbo.Account", "User_Id");
            CreateIndex("dbo.Account", "Group_Id");
            AddForeignKey("dbo.Account", "User_Id", "dbo.User", "Id");
            AddForeignKey("dbo.Account", "Group_Id", "dbo.Group", "Id");
        }
    }
}
