namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAssociatedBodyToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "AssociatedBody_Id", c => c.Int());
            CreateIndex("dbo.User", "AssociatedBody_Id");
            AddForeignKey("dbo.User", "AssociatedBody_Id", "dbo.ParticipatingEntity", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "AssociatedBody_Id", "dbo.ParticipatingEntity");
            DropIndex("dbo.User", new[] { "AssociatedBody_Id" });
            DropColumn("dbo.User", "AssociatedBody_Id");
        }
    }
}
