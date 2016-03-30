namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GroupFullName : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Group", "FullName", c => c.String(maxLength: 200));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Group", "FullName");
        }
    }
}
