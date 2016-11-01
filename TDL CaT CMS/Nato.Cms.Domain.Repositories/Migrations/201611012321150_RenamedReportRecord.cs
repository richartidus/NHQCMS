namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RenamedReportRecord : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Report", newName: "Record");
        }

        public override void Down()
        {
            RenameTable(name: "dbo.Record", newName: "Report");
        }
    }
}
