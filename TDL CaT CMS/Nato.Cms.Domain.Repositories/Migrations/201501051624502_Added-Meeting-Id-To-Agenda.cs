namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedMeetingIdToAgenda : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.SectionHeader", name: "Number", newName: "MeetingId");
            RenameIndex(table: "dbo.SectionHeader", name: "IX_Number", newName: "IX_MeetingId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.SectionHeader", name: "IX_MeetingId", newName: "IX_Number");
            RenameColumn(table: "dbo.SectionHeader", name: "MeetingId", newName: "Number");
        }
    }
}
