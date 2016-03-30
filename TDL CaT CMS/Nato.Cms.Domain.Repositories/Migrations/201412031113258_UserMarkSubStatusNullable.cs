namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UserMarkSubStatusNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "SubStatus", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "SubStatus", c => c.Int(nullable: false));
        }
    }
}
