namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MeetingAttendeeArchived : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingAttendee", "Archived", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MeetingAttendee", "Archived");
        }
    }
}
