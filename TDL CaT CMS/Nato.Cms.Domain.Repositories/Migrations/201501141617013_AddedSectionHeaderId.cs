namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedSectionHeaderId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            AlterColumn("dbo.Action", "Agenda_Item_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.Action", "Agenda_Item_Id");
            AddForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            AlterColumn("dbo.Action", "Agenda_Item_Id", c => c.Int());
            CreateIndex("dbo.Action", "Agenda_Item_Id");
            AddForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem", "Id");
        }
    }
}
