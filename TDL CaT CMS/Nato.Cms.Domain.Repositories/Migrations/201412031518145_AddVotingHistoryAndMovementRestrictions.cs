namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVotingHistoryAndMovementRestrictions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.VotingHistory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocumentVotingId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        MovementId = c.Int(nullable: false),
                        VoteDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentVotingLink", t => t.DocumentVotingId, cascadeDelete: true)
                .ForeignKey("dbo.Movement", t => t.MovementId, cascadeDelete: true)
                .Index(t => t.DocumentVotingId)
                .Index(t => t.MovementId);
            
            AddColumn("dbo.Movement", "AllowRevisions", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.VotingHistory", "MovementId", "dbo.Movement");
            DropForeignKey("dbo.VotingHistory", "DocumentVotingId", "dbo.DocumentVotingLink");
            DropIndex("dbo.VotingHistory", new[] { "MovementId" });
            DropIndex("dbo.VotingHistory", new[] { "DocumentVotingId" });
            DropColumn("dbo.Movement", "AllowRevisions");
            DropTable("dbo.VotingHistory");
        }
    }
}
