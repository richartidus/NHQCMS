namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCarryOverBoolToRecordOfMeetingActionItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "CarryOver", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MeetingActionItem", "CarryOver");
        }
    }
}
