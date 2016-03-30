namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoveBasicPropertiesFromAc322ToIms : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "Year", c => c.Int(nullable: false));
            AddColumn("dbo.ImsDocument", "EndOfCommentOrSilence", c => c.DateTime());
            AddColumn("dbo.ImsDocument", "ActionSheetRequired", c => c.Boolean(nullable: false));
            DropColumn("dbo.AC322", "Year");
            DropColumn("dbo.AC322", "EndOfCommentOrSilence");
            DropColumn("dbo.AC322", "ActionSheetRequired");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AC322", "ActionSheetRequired", c => c.Boolean(nullable: false));
            AddColumn("dbo.AC322", "EndOfCommentOrSilence", c => c.DateTime());
            AddColumn("dbo.AC322", "Year", c => c.Int(nullable: false));
            DropColumn("dbo.ImsDocument", "ActionSheetRequired");
            DropColumn("dbo.ImsDocument", "EndOfCommentOrSilence");
            DropColumn("dbo.ImsDocument", "Year");
        }
    }
}
