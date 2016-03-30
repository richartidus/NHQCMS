namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddEndDateToDocumentCollaboration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentCollaborations", "EndDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentCollaborations", "EndDate");
        }
    }
}
