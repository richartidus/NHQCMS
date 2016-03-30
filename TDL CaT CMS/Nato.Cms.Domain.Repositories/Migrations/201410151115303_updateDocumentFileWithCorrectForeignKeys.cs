namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateDocumentFileWithCorrectForeignKeys : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentFile", "Classification_Id", "dbo.Classification");
            DropForeignKey("dbo.DocumentFile", "Releasability_Id", "dbo.Releasability");
            DropIndex("dbo.DocumentFile", new[] { "Classification_Id" });
            DropIndex("dbo.DocumentFile", new[] { "Releasability_Id" });
            RenameColumn(table: "dbo.DocumentFile", name: "Classification_Id", newName: "ClassificationId");
            RenameColumn(table: "dbo.DocumentFile", name: "Releasability_Id", newName: "ReleasabilityId");
            AlterColumn("dbo.DocumentFile", "ClassificationId", c => c.Int(nullable: false));
            AlterColumn("dbo.DocumentFile", "ReleasabilityId", c => c.Int(nullable: false));
            CreateIndex("dbo.DocumentFile", "ClassificationId");
            CreateIndex("dbo.DocumentFile", "ReleasabilityId");
            AddForeignKey("dbo.DocumentFile", "ClassificationId", "dbo.Classification", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DocumentFile", "ReleasabilityId", "dbo.Releasability", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "ReleasabilityId", "dbo.Releasability");
            DropForeignKey("dbo.DocumentFile", "ClassificationId", "dbo.Classification");
            DropIndex("dbo.DocumentFile", new[] { "ReleasabilityId" });
            DropIndex("dbo.DocumentFile", new[] { "ClassificationId" });
            AlterColumn("dbo.DocumentFile", "ReleasabilityId", c => c.Int());
            AlterColumn("dbo.DocumentFile", "ClassificationId", c => c.Int());
            RenameColumn(table: "dbo.DocumentFile", name: "ReleasabilityId", newName: "Releasability_Id");
            RenameColumn(table: "dbo.DocumentFile", name: "ClassificationId", newName: "Classification_Id");
            CreateIndex("dbo.DocumentFile", "Releasability_Id");
            CreateIndex("dbo.DocumentFile", "Classification_Id");
            AddForeignKey("dbo.DocumentFile", "Releasability_Id", "dbo.Releasability", "Id");
            AddForeignKey("dbo.DocumentFile", "Classification_Id", "dbo.Classification", "Id");
        }
    }
}
