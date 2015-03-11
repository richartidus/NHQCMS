namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removeRequiredConstraintForAuthor : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropIndex("dbo.File", new[] { "Author_Id" });
            AlterColumn("dbo.File", "Author_Id", c => c.Int());
            CreateIndex("dbo.File", "Author_Id");
            AddForeignKey("dbo.File", "Author_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropIndex("dbo.File", new[] { "Author_Id" });
            AlterColumn("dbo.File", "Author_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.File", "Author_Id");
            AddForeignKey("dbo.File", "Author_Id", "dbo.User", "Id", cascadeDelete: true);
        }
    }
}
