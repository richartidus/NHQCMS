namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSequenceStateToDgwmWorkflow : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DgwmWorkflow", "SequenceState", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DgwmWorkflow", "SequenceState");
        }
    }
}
