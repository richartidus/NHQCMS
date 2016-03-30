namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeNsnDsnLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "NsnDsn", c => c.String(nullable: false, maxLength: 8));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "NsnDsn", c => c.String(nullable: false, maxLength: 30));
        }
    }
}
