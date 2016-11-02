namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenamedAgendaItemToAgendaAgendaItem : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.AgendaItem", newName: "AgendaAgendaItem");
            AlterColumn("dbo.AgendaAgendaItem", "Name", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AgendaAgendaItem", "Name", c => c.String(nullable: false, maxLength: 256));
            RenameTable(name: "dbo.AgendaAgendaItem", newName: "AgendaItem");
        }
    }
}
