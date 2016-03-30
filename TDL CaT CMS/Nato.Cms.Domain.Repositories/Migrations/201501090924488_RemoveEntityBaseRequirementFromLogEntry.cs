namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveEntityBaseRequirementFromLogEntry : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.LogEntry", "Archived");
        }
        
        public override void Down()
        {
            AddColumn("dbo.LogEntry", "Archived", c => c.Boolean(nullable: false));
        }
    }
}
