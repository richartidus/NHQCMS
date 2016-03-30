namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeUserCountryToUseNationId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "Country_Id", c => c.Int());
            CreateIndex("dbo.User", "Country_Id");
            AddForeignKey("dbo.User", "Country_Id", "dbo.Nation", "Id");
            DropColumn("dbo.User", "Country");
        }
        
        public override void Down()
        {
            AddColumn("dbo.User", "Country", c => c.String(nullable: false, maxLength: 50));
            DropForeignKey("dbo.User", "Country_Id", "dbo.Nation");
            DropIndex("dbo.User", new[] { "Country_Id" });
            DropColumn("dbo.User", "Country_Id");
        }
    }
}
