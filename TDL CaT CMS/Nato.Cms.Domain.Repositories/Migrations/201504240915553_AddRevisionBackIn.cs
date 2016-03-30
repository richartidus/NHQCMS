namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRevisionBackIn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItemResponse", "RevisionId", c => c.Int(nullable: false));
            CreateIndex("dbo.ActionItemResponse", "RevisionId");
            AddForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision");
            DropIndex("dbo.ActionItemResponse", new[] { "RevisionId" });
            DropColumn("dbo.ActionItemResponse", "RevisionId");
        }
    }
}
