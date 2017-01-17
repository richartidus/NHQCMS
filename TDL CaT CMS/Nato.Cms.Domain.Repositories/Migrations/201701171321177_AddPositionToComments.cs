namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPositionToComments : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.RecordActionComment", "Position", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.RecordActionComment", "Position");
        }
    }
}
