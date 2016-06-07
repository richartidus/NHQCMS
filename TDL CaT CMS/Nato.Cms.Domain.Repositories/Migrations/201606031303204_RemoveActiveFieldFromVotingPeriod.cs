namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveActiveFieldFromVotingPeriod : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.VotingPeriod", "Active");
        }
        
        public override void Down()
        {
            AddColumn("dbo.VotingPeriod", "Active", c => c.Boolean(nullable: false));
        }
    }
}
