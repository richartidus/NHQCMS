namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMilitaryServiceToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "MilitaryService_Id", c => c.Int());
            CreateIndex("dbo.User", "MilitaryService_Id");
            AddForeignKey("dbo.User", "MilitaryService_Id", "dbo.MilitaryService", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "MilitaryService_Id", "dbo.MilitaryService");
            DropIndex("dbo.User", new[] { "MilitaryService_Id" });
            DropColumn("dbo.User", "MilitaryService_Id");
        }
    }
}
