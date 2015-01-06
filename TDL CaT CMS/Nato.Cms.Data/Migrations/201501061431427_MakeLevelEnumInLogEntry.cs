namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeLevelEnumInLogEntry : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.LogEntry", "Level", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.LogEntry", "Level", c => c.String(nullable: false));
        }
    }
}
