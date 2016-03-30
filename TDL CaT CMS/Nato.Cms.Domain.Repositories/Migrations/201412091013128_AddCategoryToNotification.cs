namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCategoryToNotification : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Notification", "Category", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Notification", "Category");
        }
    }
}
