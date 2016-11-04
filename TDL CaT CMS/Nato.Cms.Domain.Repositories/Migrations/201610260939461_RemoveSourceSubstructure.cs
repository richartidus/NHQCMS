namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSourceSubstructure : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AC322", "SourceSubstructure_Id", "dbo.Group");
            DropIndex("dbo.AC322", new[] { "SourceSubstructure_Id" });
            DropColumn("dbo.AC322", "SourceSubstructure_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AC322", "SourceSubstructure_Id", c => c.Int());
            CreateIndex("dbo.AC322", "SourceSubstructure_Id");
            AddForeignKey("dbo.AC322", "SourceSubstructure_Id", "dbo.Group", "Id");
        }
    }
}
