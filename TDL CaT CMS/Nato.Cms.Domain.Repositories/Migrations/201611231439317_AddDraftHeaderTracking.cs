namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDraftHeaderTracking : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "HeaderLogo_Id", c => c.Int());
            AddColumn("dbo.ImsHeaderLogo", "DraftHeader", c => c.Boolean(nullable: false));
            CreateIndex("dbo.AC322", "HeaderLogo_Id");
            AddForeignKey("dbo.AC322", "HeaderLogo_Id", "dbo.ImsHeaderLogo", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "HeaderLogo_Id", "dbo.ImsHeaderLogo");
            DropIndex("dbo.AC322", new[] { "HeaderLogo_Id" });
            DropColumn("dbo.ImsHeaderLogo", "DraftHeader");
            DropColumn("dbo.AC322", "HeaderLogo_Id");
        }
    }
}
