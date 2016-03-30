namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveLocationFromFileTable : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.DocumentFile", "Location");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentFile", "Location", c => c.String(nullable: false, maxLength: 400));
        }
    }
}
