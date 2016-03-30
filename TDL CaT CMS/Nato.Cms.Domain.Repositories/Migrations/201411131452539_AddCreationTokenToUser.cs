namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCreationTokenToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "CreationToken", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.User", "CreationToken");
        }
    }
}
