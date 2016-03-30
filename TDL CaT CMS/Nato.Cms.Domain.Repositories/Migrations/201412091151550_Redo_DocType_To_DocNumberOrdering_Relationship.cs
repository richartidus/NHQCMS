namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Redo_DocType_To_DocNumberOrdering_Relationship : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentNumberComponentOrdering", "DocTypeId", "dbo.DocumentType");
            DropIndex("dbo.DocumentNumberComponentOrdering", new[] { "DocTypeId" });
            AddColumn("dbo.DocumentType", "DocNumberOrderId", c => c.Int(nullable: false));
            AlterColumn("dbo.DocumentFile", "DLCPNumber", c => c.Int());
            CreateIndex("dbo.DocumentType", "DocNumberOrderId");
            AddForeignKey("dbo.DocumentType", "DocNumberOrderId", "dbo.DocumentNumberComponentOrdering", "Id", cascadeDelete: true);
            DropColumn("dbo.DocumentNumberComponentOrdering", "DocTypeId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentNumberComponentOrdering", "DocTypeId", c => c.Int(nullable: false));
            DropForeignKey("dbo.DocumentType", "DocNumberOrderId", "dbo.DocumentNumberComponentOrdering");
            DropIndex("dbo.DocumentType", new[] { "DocNumberOrderId" });
            AlterColumn("dbo.DocumentFile", "DLCPNumber", c => c.Int(nullable: false));
            DropColumn("dbo.DocumentType", "DocNumberOrderId");
            CreateIndex("dbo.DocumentNumberComponentOrdering", "DocTypeId");
            AddForeignKey("dbo.DocumentNumberComponentOrdering", "DocTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
        }
    }
}
