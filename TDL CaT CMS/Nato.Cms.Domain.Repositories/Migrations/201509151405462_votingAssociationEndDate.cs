namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class votingAssociationEndDate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.VotingPeriod", "VotingAssociationDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.VotingPeriod", "VotingAssociationDate");
        }
    }
}
