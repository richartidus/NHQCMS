namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRevisionFromReportReference : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReportReference", "FK_dbo.ReportReference_dbo.File_DocumentId");
            DropForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision");
            DropIndex("dbo.ReportReference", new[] { "RevisionId" });
            DropColumn("dbo.ReportReference", "RevisionId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ReportReference", "RevisionId", c => c.Int(nullable: false));
            CreateIndex("dbo.ReportReference", "RevisionId");
            AddForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision", "Id", cascadeDelete: true);
        }
    }
}
