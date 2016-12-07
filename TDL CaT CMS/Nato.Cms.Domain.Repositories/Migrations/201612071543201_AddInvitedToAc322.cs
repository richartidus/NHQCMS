namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddInvitedToAc322 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Ac322Document", "Invited", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Ac322Document", "Invited");
        }
    }
}
