namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAwaitingToNotifyActionOfficersToDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "AwaitingToNotifyActionOfficers", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ImsDocument", "AwaitingToNotifyActionOfficers");
        }
    }
}
