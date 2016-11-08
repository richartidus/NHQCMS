namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserToLog : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.LogEntry", "Username", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.LogEntry", "Username");
        }
    }
}
