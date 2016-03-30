namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAccountRequestReason : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "RequestReason", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Account", "RequestReason");
        }
    }
}
