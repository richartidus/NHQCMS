namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBoldItemToActionItemResponse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", c => c.Int());
            CreateIndex("dbo.ActionItemResponse", "IntroducedAtMeeting_Id");
            AddForeignKey("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", "dbo.Meeting", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropIndex("dbo.ActionItemResponse", new[] { "IntroducedAtMeeting_Id" });
            DropColumn("dbo.ActionItemResponse", "IntroducedAtMeeting_Id");
        }
    }
}
