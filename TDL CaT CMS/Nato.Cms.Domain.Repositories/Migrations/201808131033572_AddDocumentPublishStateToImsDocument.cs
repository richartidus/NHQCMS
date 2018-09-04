namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentPublishStateToImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "DocumentState", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ImsDocument", "DocumentState");
        }
    }
}
