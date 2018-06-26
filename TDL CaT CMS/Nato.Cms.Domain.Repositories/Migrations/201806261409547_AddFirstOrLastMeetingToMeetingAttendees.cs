namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFirstOrLastMeetingToMeetingAttendees : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.MeetingAttendees", newName: "MeetingAttendeesOLD");
            CreateTable(
                "dbo.MeetingAttendee",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsFirstMeeting = c.Boolean(nullable: false),
                        IsLastMeeting = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(nullable: false),
                        Meeting_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .Index(t => t.User_Id)
                .Index(t => t.Meeting_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingAttendee", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.MeetingAttendee", "User_Id", "dbo.User");
            DropIndex("dbo.MeetingAttendee", new[] { "Meeting_Id" });
            DropIndex("dbo.MeetingAttendee", new[] { "User_Id" });
            DropTable("dbo.MeetingAttendee");
            RenameTable(name: "dbo.MeetingAttendeesOLD", newName: "MeetingAttendees");
        }
    }
}
