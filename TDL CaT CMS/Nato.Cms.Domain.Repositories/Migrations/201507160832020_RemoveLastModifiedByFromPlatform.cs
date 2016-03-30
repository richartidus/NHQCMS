namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveLastModifiedByFromPlatform : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Platform", "LastModifiedById", "dbo.User");
            DropIndex("dbo.Platform", new[] { "LastModifiedById" });
            DropColumn("dbo.Platform", "LastModifiedById");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Platform", "LastModifiedById", c => c.Int(nullable: false));
            CreateIndex("dbo.Platform", "LastModifiedById");
            AddForeignKey("dbo.Platform", "LastModifiedById", "dbo.User", "Id", cascadeDelete: true);
        }
    }
}
