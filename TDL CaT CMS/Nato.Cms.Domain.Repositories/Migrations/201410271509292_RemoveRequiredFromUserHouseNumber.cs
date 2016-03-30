namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRequiredFromUserHouseNumber : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "HouseNo", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "HouseNo", c => c.String(nullable: false, maxLength: 30));
        }
    }
}
