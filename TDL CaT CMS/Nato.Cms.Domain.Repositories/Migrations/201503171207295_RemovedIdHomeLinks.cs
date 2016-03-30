namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemovedIdHomeLinks : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.HomeGroupLinkModels", "Archived", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.HomeGroupLinkModels", "Archived");
        }
    }
}
