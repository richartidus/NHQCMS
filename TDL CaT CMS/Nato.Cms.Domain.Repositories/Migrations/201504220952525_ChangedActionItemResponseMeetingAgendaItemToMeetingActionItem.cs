namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangedActionItemResponseMeetingAgendaItemToMeetingActionItem : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ActionItemResponse", name: "MeetingAgendaItemId", newName: "MeetingActionItemId");
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_MeetingAgendaItemId", newName: "IX_MeetingActionItemId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ActionItemResponse", name: "IX_MeetingActionItemId", newName: "IX_MeetingAgendaItemId");
            RenameColumn(table: "dbo.ActionItemResponse", name: "MeetingActionItemId", newName: "MeetingAgendaItemId");
        }
    }
}
