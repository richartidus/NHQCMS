namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddClassificationAndReleasabilityToActions : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BaseAction", "InheritMeetingsSecurity", c => c.Boolean(nullable: false));
            AddColumn("dbo.BaseAction", "Classification_Id", c => c.Int());
            AddColumn("dbo.BaseAction", "Releasability_Id", c => c.Int());
            CreateIndex("dbo.BaseAction", "Classification_Id");
            CreateIndex("dbo.BaseAction", "Releasability_Id");
            AddForeignKey("dbo.BaseAction", "Classification_Id", "dbo.Classification", "Id");
            AddForeignKey("dbo.BaseAction", "Releasability_Id", "dbo.Releasability", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BaseAction", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.BaseAction", "Classification_Id", "dbo.Classification");
            DropIndex("dbo.BaseAction", new[] { "Releasability_Id" });
            DropIndex("dbo.BaseAction", new[] { "Classification_Id" });
            DropColumn("dbo.BaseAction", "Releasability_Id");
            DropColumn("dbo.BaseAction", "Classification_Id");
            DropColumn("dbo.BaseAction", "InheritMeetingsSecurity");
        }
    }
}
