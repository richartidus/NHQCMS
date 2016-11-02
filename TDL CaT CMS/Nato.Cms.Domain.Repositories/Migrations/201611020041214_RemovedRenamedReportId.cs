namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemovedRenamedReportId : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.RecordSectionHeader", name: "ReportId", newName: "Record_Id");
            RenameIndex(table: "dbo.RecordSectionHeader", name: "IX_ReportId", newName: "IX_Record_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.RecordSectionHeader", name: "IX_Record_Id", newName: "IX_ReportId");
            RenameColumn(table: "dbo.RecordSectionHeader", name: "Record_Id", newName: "ReportId");
        }
    }
}
