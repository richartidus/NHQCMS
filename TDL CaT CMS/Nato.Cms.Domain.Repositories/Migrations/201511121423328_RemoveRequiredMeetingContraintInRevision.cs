namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRequiredMeetingContraintInRevision : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.Revision", new[] { "Meeting_Id" });
            AlterColumn("dbo.Revision", "Meeting_Id", c => c.Int());
            CreateIndex("dbo.Revision", "Meeting_Id");
            AddForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.Revision", new[] { "Meeting_Id" });
            AlterColumn("dbo.Revision", "Meeting_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.Revision", "Meeting_Id");
            AddForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
