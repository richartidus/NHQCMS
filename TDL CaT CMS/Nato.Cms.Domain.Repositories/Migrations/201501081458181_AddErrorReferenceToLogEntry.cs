namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddErrorReferenceToLogEntry : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LogEntry", "ErrorReference", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.LogEntry", "ErrorReference");
        }
    }
}
