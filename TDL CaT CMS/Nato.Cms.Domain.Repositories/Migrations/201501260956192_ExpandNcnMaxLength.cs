namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ExpandNcnMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.User", "NsnDsn", c => c.String(maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.User", "NsnDsn", c => c.String(maxLength: 8));
        }
    }
}
