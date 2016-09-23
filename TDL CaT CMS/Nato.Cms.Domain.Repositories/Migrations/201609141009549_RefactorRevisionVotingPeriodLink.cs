namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactorRevisionVotingPeriodLink : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.VotingHistory", "DocumentVotingId", "dbo.DocumentVotingLink");
            DropIndex("dbo.DocumentVotingLink", new[] { "RevisionId" });
            DropIndex("dbo.VotingHistory", new[] { "DocumentVotingId" });
            CreateTable(
                "dbo.RevisionVotingPeriodLinkMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Start = c.DateTimeOffset(nullable: false, precision: 0),
                        End = c.DateTimeOffset(nullable: false, precision: 0),
                        Archived = c.Boolean(nullable: false),
                        Revision_Id = c.Int(nullable: false),
                        VotingPeriod_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .ForeignKey("dbo.VotingPeriod", t => t.VotingPeriod_Id, cascadeDelete: true)
                .Index(t => t.Revision_Id)
                .Index(t => t.VotingPeriod_Id);
            
            AddColumn("dbo.VotingHistory", "RevisionVotingPeriodLink_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.VotingPeriod", "PeriodStart", c => c.DateTimeOffset(nullable: false, precision: 7));
            AlterColumn("dbo.VotingPeriod", "PeriodEnd", c => c.DateTimeOffset(nullable: false, precision: 7));
            AlterColumn("dbo.VotingPeriod", "VotingAssociationDate", c => c.DateTimeOffset(nullable: false, precision: 7));
            CreateIndex("dbo.VotingHistory", "RevisionVotingPeriodLink_Id");
            AddForeignKey("dbo.VotingHistory", "RevisionVotingPeriodLink_Id", "dbo.RevisionVotingPeriodLinkMap", "Id", cascadeDelete: true);
            DropColumn("dbo.VotingHistory", "DocumentVotingId");
            DropTable("dbo.DocumentVotingLink");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.DocumentVotingLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RevisionId = c.Int(nullable: false),
                        VotingPeriodId = c.Int(nullable: false),
                        VotingStarted = c.DateTime(nullable: false),
                        VotingEnded = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.VotingHistory", "DocumentVotingId", c => c.Int(nullable: false));
            DropForeignKey("dbo.VotingHistory", "RevisionVotingPeriodLink_Id", "dbo.RevisionVotingPeriodLinkMap");
            DropForeignKey("dbo.RevisionVotingPeriodLinkMap", "VotingPeriod_Id", "dbo.VotingPeriod");
            DropForeignKey("dbo.RevisionVotingPeriodLinkMap", "Revision_Id", "dbo.Revision");
            DropIndex("dbo.VotingHistory", new[] { "RevisionVotingPeriodLink_Id" });
            DropIndex("dbo.RevisionVotingPeriodLinkMap", new[] { "VotingPeriod_Id" });
            DropIndex("dbo.RevisionVotingPeriodLinkMap", new[] { "Revision_Id" });
            AlterColumn("dbo.VotingPeriod", "VotingAssociationDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.VotingPeriod", "PeriodEnd", c => c.DateTime(nullable: false));
            AlterColumn("dbo.VotingPeriod", "PeriodStart", c => c.DateTime(nullable: false));
            DropColumn("dbo.VotingHistory", "RevisionVotingPeriodLink_Id");
            DropTable("dbo.RevisionVotingPeriodLinkMap");
            CreateIndex("dbo.VotingHistory", "DocumentVotingId");
            CreateIndex("dbo.DocumentVotingLink", "RevisionId");
            AddForeignKey("dbo.VotingHistory", "DocumentVotingId", "dbo.DocumentVotingLink", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
        }
    }
}
