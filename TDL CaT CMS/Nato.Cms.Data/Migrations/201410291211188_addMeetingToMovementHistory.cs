namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addMeetingToMovementHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MovementHistory", "MeetingId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MovementHistory", "MeetingId");
        }
    }
}
