namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCommentSheetModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CommentSheet",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        DocId = c.Int(nullable: false),
                        ChangePropId = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        AcceptedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangePropId, cascadeDelete: true)
                .Index(t => t.ChangePropId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CommentSheet", "ChangePropId", "dbo.ChangeProposal");
            DropIndex("dbo.CommentSheet", new[] { "ChangePropId" });
            DropTable("dbo.CommentSheet");
        }
    }
}
