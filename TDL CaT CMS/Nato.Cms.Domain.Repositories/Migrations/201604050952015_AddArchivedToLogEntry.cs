namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddArchivedToLogEntry : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LogEntry", "Archived", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.LogEntry", "Archived");
        }
    }
}
