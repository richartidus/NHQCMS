namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddClassificationAndReleasabilityToActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BaseActionItem", "Classification_Id", c => c.Int());
            AddColumn("dbo.BaseActionItem", "Releasability_Id", c => c.Int());
            CreateIndex("dbo.BaseActionItem", "Classification_Id");
            CreateIndex("dbo.BaseActionItem", "Releasability_Id");
            AddForeignKey("dbo.BaseActionItem", "Classification_Id", "dbo.Classification", "Id");
            AddForeignKey("dbo.BaseActionItem", "Releasability_Id", "dbo.Releasability", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BaseActionItem", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.BaseActionItem", "Classification_Id", "dbo.Classification");
            DropIndex("dbo.BaseActionItem", new[] { "Releasability_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "Classification_Id" });
            DropColumn("dbo.BaseActionItem", "Releasability_Id");
            DropColumn("dbo.BaseActionItem", "Classification_Id");
        }
    }
}
