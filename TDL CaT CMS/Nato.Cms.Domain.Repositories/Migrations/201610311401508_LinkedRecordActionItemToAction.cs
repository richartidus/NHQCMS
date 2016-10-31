namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LinkedRecordActionItemToAction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.RecordActionItem", "RecordAction_Id", c => c.Int(nullable: false));
            AddColumn("dbo.RecordAction", "RecordActionItem_Id", c => c.Int());
            CreateIndex("dbo.RecordAction", "RecordActionItem_Id");
            CreateIndex("dbo.RecordActionItem", "RecordAction_Id");
            AddForeignKey("dbo.RecordAction", "RecordActionItem_Id", "dbo.RecordActionItem", "Id");
            AddForeignKey("dbo.RecordActionItem", "RecordAction_Id", "dbo.RecordAction", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.RecordActionItem", "RecordAction_Id", "dbo.RecordAction");
            DropForeignKey("dbo.RecordAction", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropIndex("dbo.RecordActionItem", new[] { "RecordAction_Id" });
            DropIndex("dbo.RecordAction", new[] { "RecordActionItem_Id" });
            DropColumn("dbo.RecordAction", "RecordActionItem_Id");
            DropColumn("dbo.RecordActionItem", "RecordAction_Id");
        }
    }
}
