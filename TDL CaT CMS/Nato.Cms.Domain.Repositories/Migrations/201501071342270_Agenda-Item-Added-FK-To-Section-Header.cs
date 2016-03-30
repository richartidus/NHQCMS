namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgendaItemAddedFKToSectionHeader : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AgendaItem", "Section_Header_Id", c => c.Int());
            CreateIndex("dbo.AgendaItem", "Section_Header_Id");
            AddForeignKey("dbo.AgendaItem", "Section_Header_Id", "dbo.SectionHeader", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgendaItem", "Section_Header_Id", "dbo.SectionHeader");
            DropIndex("dbo.AgendaItem", new[] { "Section_Header_Id" });
            DropColumn("dbo.AgendaItem", "Section_Header_Id");
        }
    }
}
