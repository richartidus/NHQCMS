namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UserUpdateAddress : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "AddressLine1", c => c.String(maxLength: 200));
            AddColumn("dbo.User", "AddressLine2", c => c.String(maxLength: 200));
            AddColumn("dbo.User", "AddressLine3", c => c.String(maxLength: 200));
            DropColumn("dbo.User", "AdditionalAddressInfo");
            DropColumn("dbo.User", "HouseNo");
            DropColumn("dbo.User", "Street");
        }
        
        public override void Down()
        {
            AddColumn("dbo.User", "Street", c => c.String(nullable: false, maxLength: 200));
            AddColumn("dbo.User", "HouseNo", c => c.String(maxLength: 200));
            AddColumn("dbo.User", "AdditionalAddressInfo", c => c.String(maxLength: 200));
            DropColumn("dbo.User", "AddressLine3");
            DropColumn("dbo.User", "AddressLine2");
            DropColumn("dbo.User", "AddressLine1");
        }
    }
}
