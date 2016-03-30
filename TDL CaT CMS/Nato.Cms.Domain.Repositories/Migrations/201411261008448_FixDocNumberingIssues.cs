namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixDocNumberingIssues : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "DLCPNumber", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentFile", "DLCPNumber");
        }
    }
}
