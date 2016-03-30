namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeRevisionAcceptedToRevisionApproved : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Revision", "ApprovedDate", c => c.DateTime());
            DropColumn("dbo.Revision", "AcceptedDate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Revision", "AcceptedDate", c => c.DateTime());
            DropColumn("dbo.Revision", "ApprovedDate");
        }
    }
}
