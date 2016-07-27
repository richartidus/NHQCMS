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
            AddColumn("dbo.ActionItem", "ReportId", c => c.Int(nullable: false));
            CreateIndex("dbo.ActionItem", new[] { "ReportId", "ActionItemNumber" }, unique: true, name: "ix_actionitem_report_actionitemnumber_unique");
            AddForeignKey("dbo.ActionItem", "ReportId", "dbo.Report", "Id", cascadeDelete: true);
            DropColumn("dbo.ActionItem", "MeetingId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ActionItem", "MeetingId", c => c.Int(nullable: false));
            DropForeignKey("dbo.ActionItem", "ReportId", "dbo.Report");
            DropIndex("dbo.ActionItem", "ix_actionitem_report_actionitemnumber_unique");
            DropColumn("dbo.ActionItem", "ReportId");
            CreateIndex("dbo.ActionItem", "MeetingId");
            AddForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
