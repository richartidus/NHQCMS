namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoveLongNumberToDocumentBaseClass : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Document", "DocumentNumberBase", c => c.String(nullable: false));
            DropColumn("dbo.ChangeProposal", "LongNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChangeProposal", "LongNumber", c => c.String(nullable: false));
            DropColumn("dbo.Document", "DocumentNumberBase");
        }
    }
}
