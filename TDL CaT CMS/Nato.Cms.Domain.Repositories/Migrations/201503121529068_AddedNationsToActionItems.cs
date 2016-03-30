namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedNationsToActionItems : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActionItemNations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingActionItemId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        IsIncluded = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.NationId, cascadeDelete: true)
                .ForeignKey("dbo.MeetingActionItem", t => t.MeetingActionItemId, cascadeDelete: true)
                .Index(t => t.MeetingActionItemId)
                .Index(t => t.NationId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ActionItemNations", "MeetingActionItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.ActionItemNations", "NationId", "dbo.DocumentOwner");
            DropIndex("dbo.ActionItemNations", new[] { "NationId" });
            DropIndex("dbo.ActionItemNations", new[] { "MeetingActionItemId" });
            DropTable("dbo.ActionItemNations");
        }
    }
}
