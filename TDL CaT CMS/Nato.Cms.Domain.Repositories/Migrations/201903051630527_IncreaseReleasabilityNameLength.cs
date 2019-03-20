namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IncreaseReleasabilityNameLength : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Releasability", "unique_Name");
            AlterColumn("dbo.Releasability", "Name", c => c.String(nullable: false, maxLength: 200));
            CreateIndex("dbo.Releasability", "Name", unique: true, name: "unique_Name");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Releasability", "unique_Name");
            AlterColumn("dbo.Releasability", "Name", c => c.String(nullable: false, maxLength: 60));
            CreateIndex("dbo.Releasability", "Name", unique: true, name: "unique_Name");
        }
    }
}
