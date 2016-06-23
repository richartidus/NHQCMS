namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveActivatedFromUser : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Account", "Activated");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Account", "Activated", c => c.Boolean(nullable: false));
        }
    }
}
