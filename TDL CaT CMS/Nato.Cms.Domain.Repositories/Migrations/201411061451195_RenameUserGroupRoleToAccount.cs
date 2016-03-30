namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameUserGroupRoleToAccount : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.UserGroupRole", newName: "Account");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Account", newName: "UserGroupRole");
        }
    }
}
