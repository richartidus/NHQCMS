namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SetCharacterLimitTo256OnSectionsAgendaitemsAndActions : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AgendaItem", "Name", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.Action", "Description", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.SectionHeader", "Name", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.ReportSectionHeader", "Name", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.ReportAgendaItem", "Name", c => c.String(nullable: false, maxLength: 256));
            AlterColumn("dbo.ReportAction", "Description", c => c.String(nullable: false, maxLength: 256));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ReportAction", "Description", c => c.String(nullable: false));
            AlterColumn("dbo.ReportAgendaItem", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.ReportSectionHeader", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.SectionHeader", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Action", "Description", c => c.String(nullable: false));
            AlterColumn("dbo.AgendaItem", "Name", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
