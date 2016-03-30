namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveUniqueFromAdditionalEmail : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.User", "unique_AdditionalEmail");
        }
        
        public override void Down()
        {
            CreateIndex("dbo.User", "AdditionalEmail", unique: true, name: "unique_AdditionalEmail");
        }
    }
}
