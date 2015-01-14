namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class correctCommentSheetObjectProperties : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CommentSheet", "Linkable", c => c.Boolean(nullable: false));
            DropColumn("dbo.CommentSheet", "CommentSheetNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.CommentSheet", "CommentSheetNumber", c => c.Int(nullable: false));
            DropColumn("dbo.CommentSheet", "Linkable");
        }
    }
}
