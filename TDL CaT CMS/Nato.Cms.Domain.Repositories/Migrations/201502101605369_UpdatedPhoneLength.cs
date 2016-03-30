namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatedPhoneLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "Phone", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.User", "Fax", c => c.String(maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "Fax", c => c.String(maxLength: 14));
            AlterColumn("dbo.User", "Phone", c => c.String(nullable: false, maxLength: 14));
        }
    }
}
