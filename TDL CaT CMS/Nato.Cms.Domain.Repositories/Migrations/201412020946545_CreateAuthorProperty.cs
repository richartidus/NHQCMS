namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateAuthorProperty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "AuthorId", c => c.Int());
            CreateIndex("dbo.DocumentFile", "AuthorId");
            AddForeignKey("dbo.DocumentFile", "AuthorId", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "AuthorId", "dbo.User");
            DropIndex("dbo.DocumentFile", new[] { "AuthorId" });
            DropColumn("dbo.DocumentFile", "AuthorId");
        }
    }
}
