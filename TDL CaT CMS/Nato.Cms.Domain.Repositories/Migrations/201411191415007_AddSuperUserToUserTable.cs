namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSuperUserToUserTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "SuperUser", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.User", "SuperUser");
        }
    }
}
