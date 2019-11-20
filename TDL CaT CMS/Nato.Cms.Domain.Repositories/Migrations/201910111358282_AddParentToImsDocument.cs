namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddParentToImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "ParentDocument_Id", c => c.Int());
            CreateIndex("dbo.ImsDocument", "ParentDocument_Id");
            AddForeignKey("dbo.ImsDocument", "ParentDocument_Id", "dbo.ImsDocument", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsDocument", "ParentDocument_Id", "dbo.ImsDocument");
            DropIndex("dbo.ImsDocument", new[] { "ParentDocument_Id" });
            DropColumn("dbo.ImsDocument", "ParentDocument_Id");
        }
    }
}
