namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixedAgendaAgendaItemNames : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.AgendaAgendaItem", name: "SectionHeaderId", newName: "AgendaSectionHeader_Id");
            RenameIndex(table: "dbo.AgendaAgendaItem", name: "IX_SectionHeaderId", newName: "IX_AgendaSectionHeader_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.AgendaAgendaItem", name: "IX_AgendaSectionHeader_Id", newName: "IX_SectionHeaderId");
            RenameColumn(table: "dbo.AgendaAgendaItem", name: "AgendaSectionHeader_Id", newName: "SectionHeaderId");
        }
    }
}
