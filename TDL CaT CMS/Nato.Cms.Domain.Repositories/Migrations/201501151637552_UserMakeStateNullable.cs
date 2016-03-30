namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UserMakeStateNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "State", c => c.String(maxLength: 200));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "State", c => c.String(nullable: false, maxLength: 200));
        }
    }
}
