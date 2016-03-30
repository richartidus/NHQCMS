namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsDeletedToReportActionModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportAction", "IsDeleted", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ReportAction", "IsDeleted");
        }
    }
}
