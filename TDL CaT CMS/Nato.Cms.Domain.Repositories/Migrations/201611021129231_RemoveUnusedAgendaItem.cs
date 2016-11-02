namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RemoveUnusedAgendaItem : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.RecordAgendaItem", "AgendaItem_Id", "dbo.AgendaAgendaItem");
            DropIndex("dbo.RecordAgendaItem", new[] { "AgendaItem_Id" });
            DropColumn("dbo.RecordAgendaItem", "AgendaItem_Id");
        }

        public override void Down()
        {
            AddColumn("dbo.RecordAgendaItem", "AgendaItem_Id", c => c.Int());
            CreateIndex("dbo.RecordAgendaItem", "AgendaItem_Id");
            AddForeignKey("dbo.RecordAgendaItem", "AgendaItem_Id", "dbo.AgendaAgendaItem", "Id");
        }
    }
}
