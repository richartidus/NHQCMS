namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentFile1 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.DocumentFile", "unique_Name");
            AddColumn("dbo.DocumentFile", "MeetingId", c => c.Int(nullable: false));
            AlterColumn("dbo.DocumentFile", "Name", c => c.String(nullable: false, maxLength: 400));
            CreateIndex("dbo.DocumentFile", "Name", unique: true, name: "unique_Name");
            CreateIndex("dbo.DocumentFile", "MeetingId");
            AddForeignKey("dbo.DocumentFile", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "MeetingId", "dbo.Meeting");
            DropIndex("dbo.DocumentFile", new[] { "MeetingId" });
            DropIndex("dbo.DocumentFile", "unique_Name");
            AlterColumn("dbo.DocumentFile", "Name", c => c.String(nullable: false, maxLength: 500));
            DropColumn("dbo.DocumentFile", "MeetingId");
            CreateIndex("dbo.DocumentFile", "Name", unique: true, name: "unique_Name");
        }
    }
}
