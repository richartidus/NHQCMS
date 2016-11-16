namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDraftToImsHeaderLogo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsHeaderLogo", "DraftHeader", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ImsHeaderLogo", "DraftHeader");
        }
    }
}
