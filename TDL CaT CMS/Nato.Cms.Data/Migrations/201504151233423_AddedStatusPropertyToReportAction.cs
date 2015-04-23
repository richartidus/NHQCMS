namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedStatusPropertyToReportAction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportAction", "Status", c => c.String());
            DropColumn("dbo.ActionItem", "Status");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ActionItem", "Status", c => c.String());
            DropColumn("dbo.ReportAction", "Status");
        }
    }
}
