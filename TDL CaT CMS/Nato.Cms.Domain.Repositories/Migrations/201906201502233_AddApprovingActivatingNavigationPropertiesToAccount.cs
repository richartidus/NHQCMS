namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddApprovingActivatingNavigationPropertiesToAccount : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Account", "ActivatingUserId");
            CreateIndex("dbo.Account", "ApprovingUserId");
            AddForeignKey("dbo.Account", "ActivatingUserId", "dbo.User", "Id");
            AddForeignKey("dbo.Account", "ApprovingUserId", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Account", "ApprovingUserId", "dbo.User");
            DropForeignKey("dbo.Account", "ActivatingUserId", "dbo.User");
            DropIndex("dbo.Account", new[] { "ApprovingUserId" });
            DropIndex("dbo.Account", new[] { "ActivatingUserId" });
        }
    }
}
