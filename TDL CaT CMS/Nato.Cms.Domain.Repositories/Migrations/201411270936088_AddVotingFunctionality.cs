namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVotingFunctionality : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.VotingPeriod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PeriodStart = c.DateTime(nullable: false),
                        PeriodEnd = c.DateTime(nullable: false),
                        Active = c.Boolean(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.DocumentVotingLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocumentId = c.Int(nullable: false),
                        VotingPeriodId = c.Int(nullable: false),
                        VotingStarted = c.DateTime(nullable: false),
                        VotingEnded = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentFile", t => t.DocumentId, cascadeDelete: true)
                .Index(t => t.DocumentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentVotingLink", "DocumentId", "dbo.DocumentFile");
            DropForeignKey("dbo.VotingPeriod", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.DocumentVotingLink", new[] { "DocumentId" });
            DropIndex("dbo.VotingPeriod", new[] { "MeetingId" });
            DropTable("dbo.DocumentVotingLink");
            DropTable("dbo.VotingPeriod");
        }
    }
}
