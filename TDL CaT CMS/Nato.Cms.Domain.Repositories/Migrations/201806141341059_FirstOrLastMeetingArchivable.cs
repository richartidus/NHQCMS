namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class FirstOrLastMeetingArchivable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.MeetingAttendees", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.MeetingAttendees", "User_Id", "dbo.User");
            DropIndex("dbo.MeetingAttendees", new[] { "Meeting_Id" });
            DropIndex("dbo.MeetingAttendees", new[] { "User_Id" });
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

            DropTable("dbo.MeetingAttendees");
        }

        public override void Down()
        {
            CreateTable(
                "dbo.MeetingAttendees",
                c => new
                    {
                        Meeting_Id = c.Int(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Meeting_Id, t.User_Id });

            DropForeignKey("dbo.MeetingAttendee", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.MeetingAttendee", "User_Id", "dbo.User");
            DropIndex("dbo.MeetingAttendee", new[] { "Meeting_Id" });
            DropIndex("dbo.MeetingAttendee", new[] { "User_Id" });
            DropTable("dbo.MeetingAttendee");
            CreateIndex("dbo.MeetingAttendees", "User_Id");
            CreateIndex("dbo.MeetingAttendees", "Meeting_Id");
            AddForeignKey("dbo.MeetingAttendees", "User_Id", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.MeetingAttendees", "Meeting_Id", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
