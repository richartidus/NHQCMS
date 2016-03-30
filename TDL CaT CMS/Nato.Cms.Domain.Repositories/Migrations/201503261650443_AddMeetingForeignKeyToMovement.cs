namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMeetingForeignKeyToMovement : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Movement", "MeetingId");
            AddForeignKey("dbo.Movement", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Movement", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.Movement", new[] { "MeetingId" });
        }
    }
}
