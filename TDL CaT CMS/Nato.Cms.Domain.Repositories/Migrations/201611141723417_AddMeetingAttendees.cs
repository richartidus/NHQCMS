namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMeetingAttendees : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MeetingAttendees",
                c => new
                    {
                        Meeting_Id = c.Int(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Meeting_Id, t.User_Id })
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .Index(t => t.Meeting_Id)
                .Index(t => t.User_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingAttendees", "User_Id", "dbo.User");
            DropForeignKey("dbo.MeetingAttendees", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.MeetingAttendees", new[] { "User_Id" });
            DropIndex("dbo.MeetingAttendees", new[] { "Meeting_Id" });
            DropTable("dbo.MeetingAttendees");
        }
    }
}
