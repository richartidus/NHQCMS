namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateUserLengthRequirements : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "LastName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.User", "FirstName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.User", "Organisation", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.User", "Phone", c => c.String(nullable: false, maxLength: 14));
            AlterColumn("dbo.User", "Fax", c => c.String(maxLength: 14));
            AlterColumn("dbo.User", "AdditionalAddressInfo", c => c.String(maxLength: 200));
            AlterColumn("dbo.User", "Street", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.User", "HouseNo", c => c.String(maxLength: 200));
            AlterColumn("dbo.User", "City", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.User", "ZipCode", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.User", "State", c => c.String(nullable: false, maxLength: 200));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "State", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.User", "ZipCode", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.User", "City", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.User", "HouseNo", c => c.String(maxLength: 30));
            AlterColumn("dbo.User", "Street", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.User", "AdditionalAddressInfo", c => c.String());
            AlterColumn("dbo.User", "Fax", c => c.String(maxLength: 25));
            AlterColumn("dbo.User", "Phone", c => c.String(nullable: false, maxLength: 25));
            AlterColumn("dbo.User", "Organisation", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.User", "FirstName", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.User", "LastName", c => c.String(nullable: false, maxLength: 30));
        }
    }
}
