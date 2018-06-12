namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ClassificationPositionNotNullable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Classification", "Position", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Classification", "Position");
        }
    }
}
