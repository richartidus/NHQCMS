namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAllNationsAndSCs : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MeetingActionItem", "All", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MeetingActionItem", "All");
        }
    }
}
