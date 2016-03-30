namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MeetingActionItemAndActionItem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MeetingActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Deadline = c.DateTime(nullable: false),
                        Description = c.String(nullable: false),
                        SilenceProcedure = c.Boolean(nullable: false),
                        ActionItemId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ActionItem", t => t.ActionItemId, cascadeDelete: true)
                .Index(t => t.ActionItemId);
            
            CreateTable(
                "dbo.ActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ActionItemNumber = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MeetingActionItem", "ActionItemId", "dbo.ActionItem");
            DropForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.ActionItem", new[] { "MeetingId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ActionItemId" });
            DropTable("dbo.ActionItem");
            DropTable("dbo.MeetingActionItem");
        }
    }
}
