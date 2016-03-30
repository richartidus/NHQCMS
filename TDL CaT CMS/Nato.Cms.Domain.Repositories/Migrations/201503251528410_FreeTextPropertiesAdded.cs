namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FreeTextPropertiesAdded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportSectionHeader", "FreeText", c => c.String());
            AddColumn("dbo.ReportAgendaItem", "FreeText", c => c.String());
            AddColumn("dbo.ReportAction", "FreeText", c => c.String());
            AddColumn("dbo.ReportReference", "FreeText", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ReportReference", "FreeText");
            DropColumn("dbo.ReportAction", "FreeText");
            DropColumn("dbo.ReportAgendaItem", "FreeText");
            DropColumn("dbo.ReportSectionHeader", "FreeText");
        }
    }
}
