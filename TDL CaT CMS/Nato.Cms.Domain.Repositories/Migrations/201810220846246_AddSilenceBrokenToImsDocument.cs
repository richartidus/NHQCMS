namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSilenceBrokenToImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "SilenceBroken", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ImsDocument", "SilenceBroken");
        }
    }
}
