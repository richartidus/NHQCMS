namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedPublishedFilesToRevision : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Revision", name: "File_Id", newName: "DraftFile_Id");
            RenameIndex(table: "dbo.Revision", name: "IX_File_Id", newName: "IX_DraftFile_Id");
            AddColumn("dbo.Revision", "PublishedFile_Id", c => c.Int());
            AddColumn("dbo.Revision", "PublishedOriginalFile_Id", c => c.Int());
            CreateIndex("dbo.Revision", "PublishedFile_Id");
            CreateIndex("dbo.Revision", "PublishedOriginalFile_Id");
            AddForeignKey("dbo.Revision", "PublishedFile_Id", "dbo.File", "Id");
            AddForeignKey("dbo.Revision", "PublishedOriginalFile_Id", "dbo.File", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Revision", "PublishedOriginalFile_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "PublishedFile_Id", "dbo.File");
            DropIndex("dbo.Revision", new[] { "PublishedOriginalFile_Id" });
            DropIndex("dbo.Revision", new[] { "PublishedFile_Id" });
            DropColumn("dbo.Revision", "PublishedOriginalFile_Id");
            DropColumn("dbo.Revision", "PublishedFile_Id");
            RenameIndex(table: "dbo.Revision", name: "IX_DraftFile_Id", newName: "IX_File_Id");
            RenameColumn(table: "dbo.Revision", name: "DraftFile_Id", newName: "File_Id");
        }
    }
}
