namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeEndDateOfSilenceOrCommentNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AC322", "EndOfCommentOrSilence", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AC322", "EndOfCommentOrSilence", c => c.DateTime(nullable: false));
        }
    }
}
