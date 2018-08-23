namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBranchHeadToBranch : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Branch", "BranchHead_Id", c => c.Int());
            CreateIndex("dbo.Branch", "BranchHead_Id");
            AddForeignKey("dbo.Branch", "BranchHead_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Branch", "BranchHead_Id", "dbo.User");
            DropIndex("dbo.Branch", new[] { "BranchHead_Id" });
            DropColumn("dbo.Branch", "BranchHead_Id");
        }
    }
}
