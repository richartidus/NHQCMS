namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemovedAddToNextAgendaElement : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.AgendaItem", "Use_Next_Agenda");
            DropColumn("dbo.SectionHeader", "Use_Next_Agenda");
        }
        
        public override void Down()
        {
            AddColumn("dbo.SectionHeader", "Use_Next_Agenda", c => c.Boolean(nullable: false));
            AddColumn("dbo.AgendaItem", "Use_Next_Agenda", c => c.Boolean(nullable: false));
        }
    }
}
