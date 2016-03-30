namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVoteFromParameterToMovement : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Movement", "VoteFrom", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Movement", "VoteFrom");
        }
    }
}
