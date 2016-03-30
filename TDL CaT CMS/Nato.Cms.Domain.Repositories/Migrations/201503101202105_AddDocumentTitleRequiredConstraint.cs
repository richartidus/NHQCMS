namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentTitleRequiredConstraint : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Document", "Title", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Document", "Title", c => c.String());
        }
    }
}
