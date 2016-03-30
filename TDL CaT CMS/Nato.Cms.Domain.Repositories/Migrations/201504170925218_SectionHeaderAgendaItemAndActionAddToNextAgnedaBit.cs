namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SectionHeaderAgendaItemAndActionAddToNextAgnedaBit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportSectionHeader", "AddToNextAgenda", c => c.Boolean(nullable: false));
            AddColumn("dbo.ReportAgendaItem", "AddToNextAgenda", c => c.Boolean(nullable: false));
            AddColumn("dbo.ReportAction", "AddToNextAgenda", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ReportAction", "AddToNextAgenda");
            DropColumn("dbo.ReportAgendaItem", "AddToNextAgenda");
            DropColumn("dbo.ReportSectionHeader", "AddToNextAgenda");
        }
    }
}
