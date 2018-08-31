namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRowVersionToRecordActionComments : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BaseAction", "RowVersion", c => c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"));
            AddColumn("dbo.RecordActionComment", "RowVersion", c => c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.RecordActionComment", "RowVersion");
            DropColumn("dbo.BaseAction", "RowVersion");
        }
    }
}
