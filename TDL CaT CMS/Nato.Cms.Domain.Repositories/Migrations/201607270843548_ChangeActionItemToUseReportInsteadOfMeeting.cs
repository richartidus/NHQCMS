namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeActionItemToUseReportInsteadOfMeeting : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.ActionItem", new[] { "MeetingId" });
            AddColumn("dbo.ActionItem", "Report_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.ActionItem", "Report_Id");
            AddForeignKey("dbo.ActionItem", "Report_Id", "dbo.Report", "Id", cascadeDelete: true);
            DropColumn("dbo.ActionItem", "MeetingId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ActionItem", "MeetingId", c => c.Int(nullable: false));
            DropForeignKey("dbo.ActionItem", "Report_Id", "dbo.Report");
            DropIndex("dbo.ActionItem", new[] { "Report_Id" });
            DropColumn("dbo.ActionItem", "Report_Id");
            CreateIndex("dbo.ActionItem", "MeetingId");
            AddForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
