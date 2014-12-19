namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgendaremovedHasRequiredfromSectionHeaderMap : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem");
            DropIndex("dbo.SectionHeader", new[] { "AgendaItemIds_Id" });
            AlterColumn("dbo.SectionHeader", "AgendaItemIds_Id", c => c.Int());
            CreateIndex("dbo.SectionHeader", "AgendaItemIds_Id");
            AddForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem");
            DropIndex("dbo.SectionHeader", new[] { "AgendaItemIds_Id" });
            AlterColumn("dbo.SectionHeader", "AgendaItemIds_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.SectionHeader", "AgendaItemIds_Id");
            AddForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem", "Id", cascadeDelete: true);
        }
    }
}
