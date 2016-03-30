namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PlatformOptionalDates : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Platform", "ReviewDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Platform", "ReviewDate", c => c.DateTime(nullable: false));
        }
    }
}
