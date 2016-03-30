namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAgendaItemAndMakeNullable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "AgendaItemId", c => c.Int(nullable: false));
            CreateIndex("dbo.MeetingActionItem", "AgendaItemId");
            AddForeignKey("dbo.MeetingActionItem", "AgendaItemId", "dbo.AgendaItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingActionItem", "AgendaItemId", "dbo.AgendaItem");
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            DropColumn("dbo.MeetingActionItem", "AgendaItemId");
        }
    }
}
