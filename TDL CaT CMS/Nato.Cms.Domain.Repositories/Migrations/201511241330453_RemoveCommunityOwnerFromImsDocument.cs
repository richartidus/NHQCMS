namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveCommunityOwnerFromImsDocument : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ImsDocument", "Owner_Id", "dbo.Community");
            DropIndex("dbo.ImsDocument", new[] { "Owner_Id" });
            DropColumn("dbo.ImsDocument", "Owner_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ImsDocument", "Owner_Id", c => c.Int());
            CreateIndex("dbo.ImsDocument", "Owner_Id");
            AddForeignKey("dbo.ImsDocument", "Owner_Id", "dbo.Community", "Id");
        }
    }
}
