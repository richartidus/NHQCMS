namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedClosedToMeeting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Meeting", "Closed", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Meeting", "Closed");
        }
    }
}
