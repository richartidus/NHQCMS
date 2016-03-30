namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddStatusToMeeting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Meeting", "Status", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Meeting", "Status");
        }
    }
}
