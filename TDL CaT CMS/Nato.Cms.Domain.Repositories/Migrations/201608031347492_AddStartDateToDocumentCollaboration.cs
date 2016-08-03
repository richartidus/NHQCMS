namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddStartDateToDocumentCollaboration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentCollaborations", "StartDate", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.DocumentCollaborations", "StartDate");
        }
    }
}
