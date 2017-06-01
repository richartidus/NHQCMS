namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixVotingHistoryUsingNation : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.VotingHistory", "NationId", "VotingEntityId");
        }
        
        public override void Down()
        {
            RenameColumn("dbo.VotingHistory", "VotingEntityId", "NationId");
        }
    }
}
