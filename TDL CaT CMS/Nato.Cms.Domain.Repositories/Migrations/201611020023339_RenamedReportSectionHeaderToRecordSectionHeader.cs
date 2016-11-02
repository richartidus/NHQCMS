namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenamedReportSectionHeaderToRecordSectionHeader : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ReportSectionHeader", newName: "RecordSectionHeader");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.RecordSectionHeader", newName: "ReportSectionHeader");
        }
    }
}
