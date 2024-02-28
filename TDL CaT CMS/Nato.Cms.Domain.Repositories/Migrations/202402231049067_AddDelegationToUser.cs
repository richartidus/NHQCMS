namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDelegationToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "Delegation_Id", c => c.Int());
            CreateIndex("dbo.User", "Delegation_Id");
            AddForeignKey("dbo.User", "Delegation_Id", "dbo.Nation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "Delegation_Id", "dbo.Nation");
            DropIndex("dbo.User", new[] { "Delegation_Id" });
            DropColumn("dbo.User", "Delegation_Id");
        }
    }
}
