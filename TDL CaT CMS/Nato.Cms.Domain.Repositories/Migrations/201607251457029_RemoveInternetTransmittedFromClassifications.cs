namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveInternetTransmittedFromClassifications : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Classification", "InternetTransmissible");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Classification", "InternetTransmissible", c => c.Boolean(nullable: false));
        }
    }
}
