namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveNumberFromChangeProposal : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ChangeProposal", "Number");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChangeProposal", "Number", c => c.Int(nullable: false));
        }
    }
}
