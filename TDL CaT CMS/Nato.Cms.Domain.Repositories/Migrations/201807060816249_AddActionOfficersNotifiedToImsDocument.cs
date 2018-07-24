namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddActionOfficersNotifiedToImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "ActionOfficersNotified", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ImsDocument", "ActionOfficersNotified");
        }
    }
}
