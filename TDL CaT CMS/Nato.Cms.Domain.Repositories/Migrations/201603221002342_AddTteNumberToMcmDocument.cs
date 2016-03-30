namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTteNumberToMcmDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.McmDocument", "TteNumber", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.McmDocument", "TteNumber");
        }
    }
}
