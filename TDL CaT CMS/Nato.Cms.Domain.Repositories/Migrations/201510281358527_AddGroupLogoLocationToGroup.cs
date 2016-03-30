namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupLogoLocationToGroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Group", "GroupLogoLocation", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Group", "GroupLogoLocation");
        }
    }
}
