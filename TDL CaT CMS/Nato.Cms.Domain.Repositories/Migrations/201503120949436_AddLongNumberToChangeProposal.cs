namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLongNumberToChangeProposal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChangeProposal", "LongNumber", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ChangeProposal", "LongNumber");
        }
    }
}
