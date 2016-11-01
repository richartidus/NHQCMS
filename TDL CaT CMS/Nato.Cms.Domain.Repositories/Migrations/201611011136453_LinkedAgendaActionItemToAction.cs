namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LinkedAgendaActionItemToAction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AgendaActionItem", "AgendaAction_Id", c => c.Int(nullable: false));
            AddColumn("dbo.AgendaAction", "AgendaActionItem_Id", c => c.Int());
            CreateIndex("dbo.AgendaAction", "AgendaActionItem_Id");
            CreateIndex("dbo.AgendaActionItem", "AgendaAction_Id");
            AddForeignKey("dbo.AgendaAction", "AgendaActionItem_Id", "dbo.AgendaActionItem", "Id");
            AddForeignKey("dbo.AgendaActionItem", "AgendaAction_Id", "dbo.AgendaAction", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgendaActionItem", "AgendaAction_Id", "dbo.AgendaAction");
            DropForeignKey("dbo.AgendaAction", "AgendaActionItem_Id", "dbo.AgendaActionItem");
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaAction_Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaActionItem_Id" });
            DropColumn("dbo.AgendaAction", "AgendaActionItem_Id");
            DropColumn("dbo.AgendaActionItem", "AgendaAction_Id");
        }
    }
}
