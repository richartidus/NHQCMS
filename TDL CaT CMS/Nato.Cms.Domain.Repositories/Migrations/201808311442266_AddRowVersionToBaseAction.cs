namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRowVersionToBaseAction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BaseAction", "RowVersion", c => c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.BaseAction", "RowVersion");
        }
    }
}
