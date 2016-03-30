namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddActionItemResponse : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActionItemResponse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        MeetingAgendaItemId = c.Int(nullable: false),
                        DocumentId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.DocumentId)
                .ForeignKey("dbo.MeetingActionItem", t => t.MeetingAgendaItemId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.MeetingAgendaItemId)
                .Index(t => t.DocumentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ActionItemResponse", "UserId", "dbo.User");
            DropForeignKey("dbo.ActionItemResponse", "MeetingAgendaItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.ActionItemResponse", "DocumentId", "dbo.Document");
            DropIndex("dbo.ActionItemResponse", new[] { "DocumentId" });
            DropIndex("dbo.ActionItemResponse", new[] { "MeetingAgendaItemId" });
            DropIndex("dbo.ActionItemResponse", new[] { "UserId" });
            DropTable("dbo.ActionItemResponse");
        }
    }
}
