namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRelatedDocumentToAc322 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "RelatedDocument_Id", c => c.Int());
            CreateIndex("dbo.AC322", "RelatedDocument_Id");
            AddForeignKey("dbo.AC322", "RelatedDocument_Id", "dbo.AC322", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "RelatedDocument_Id", "dbo.AC322");
            DropIndex("dbo.AC322", new[] { "RelatedDocument_Id" });
            DropColumn("dbo.AC322", "RelatedDocument_Id");
        }
    }
}
