namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateFKAgendaSectionHeaderAgendaItem : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AgendaItem", "Section_Header_Id", "dbo.SectionHeader");
            DropIndex("dbo.AgendaItem", new[] { "Section_Header_Id" });
            RenameColumn(table: "dbo.AgendaItem", name: "Section_Header_Id", newName: "SectionHeaderId");
            AlterColumn("dbo.AgendaItem", "SectionHeaderId", c => c.Int(nullable: false));
            CreateIndex("dbo.AgendaItem", "SectionHeaderId");
            AddForeignKey("dbo.AgendaItem", "SectionHeaderId", "dbo.SectionHeader", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgendaItem", "SectionHeaderId", "dbo.SectionHeader");
            DropIndex("dbo.AgendaItem", new[] { "SectionHeaderId" });
            AlterColumn("dbo.AgendaItem", "SectionHeaderId", c => c.Int());
            RenameColumn(table: "dbo.AgendaItem", name: "SectionHeaderId", newName: "Section_Header_Id");
            CreateIndex("dbo.AgendaItem", "Section_Header_Id");
            AddForeignKey("dbo.AgendaItem", "Section_Header_Id", "dbo.SectionHeader", "Id");
        }
    }
}
