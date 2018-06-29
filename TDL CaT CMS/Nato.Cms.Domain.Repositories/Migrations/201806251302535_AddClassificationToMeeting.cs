namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddClassificationToMeeting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Meeting", "Classification_Id", c => c.Int());
            CreateIndex("dbo.Meeting", "Classification_Id");
            AddForeignKey("dbo.Meeting", "Classification_Id", "dbo.Classification", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Meeting", "Classification_Id", "dbo.Classification");
            DropIndex("dbo.Meeting", new[] { "Classification_Id" });
            DropColumn("dbo.Meeting", "Classification_Id");
        }
    }
}
