namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReaddRevisionFromReportReference : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReportReference", "RevisionId", c => c.Int(nullable: false));
            CreateIndex("dbo.ReportReference", "RevisionId");
            AddForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision");
            DropIndex("dbo.ReportReference", new[] { "RevisionId" });
            DropColumn("dbo.ReportReference", "RevisionId");
        }
    }
}
