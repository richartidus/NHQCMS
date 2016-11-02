namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRecordActionComment : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RecordActionComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RecordActionItemState = c.Int(nullable: false),
                        Comment = c.String(),
                        Archived = c.Boolean(nullable: false),
                        RecordAction_Id = c.Int(nullable: false),
                        RecordActionItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordAction", t => t.RecordAction_Id)
                .ForeignKey("dbo.RecordActionItem", t => t.RecordActionItem_Id)
                .Index(t => t.RecordAction_Id)
                .Index(t => t.RecordActionItem_Id);
            
            DropColumn("dbo.RecordAction", "Comments");
        }
        
        public override void Down()
        {
            AddColumn("dbo.RecordAction", "Comments", c => c.String());
            DropForeignKey("dbo.RecordActionComment", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.RecordActionComment", "RecordAction_Id", "dbo.RecordAction");
            DropIndex("dbo.RecordActionComment", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.RecordActionComment", new[] { "RecordAction_Id" });
            DropTable("dbo.RecordActionComment");
        }
    }
}
