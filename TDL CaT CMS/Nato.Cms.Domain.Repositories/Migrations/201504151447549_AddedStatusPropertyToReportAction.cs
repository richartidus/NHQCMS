namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedStatusPropertyToReportAction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportAction", "Status", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ReportAction", "Status");
        }
    }
}
