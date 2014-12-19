namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class agendaupdatedsectionheader : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem");
            DropIndex("dbo.SectionHeader", new[] { "AgendaItemIds_Id" });
            AddColumn("dbo.SectionHeader", "Meeting_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.SectionHeader", "Meeting_Id");
            AddForeignKey("dbo.SectionHeader", "Meeting_Id", "dbo.Meeting", "Id", cascadeDelete: true);
            DropColumn("dbo.SectionHeader", "AgendaItemIds_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.SectionHeader", "AgendaItemIds_Id", c => c.Int());
            DropForeignKey("dbo.SectionHeader", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.SectionHeader", new[] { "Meeting_Id" });
            DropColumn("dbo.SectionHeader", "Meeting_Id");
            CreateIndex("dbo.SectionHeader", "AgendaItemIds_Id");
            AddForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem", "Id");
        }
    }
}
