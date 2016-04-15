namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeLogEntryToDateTimeOffset : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.LogEntry", "Time", c => c.DateTimeOffset(nullable: false, precision: 7));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.LogEntry", "Time", c => c.DateTime(nullable: false));
        }
    }
}
