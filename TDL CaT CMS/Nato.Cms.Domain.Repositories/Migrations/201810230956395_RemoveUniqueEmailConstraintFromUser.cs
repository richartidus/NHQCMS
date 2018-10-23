namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveUniqueEmailConstraintFromUser : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.User", "unique_Email");
            CreateIndex("dbo.User", "Email", name: "unique_Email");
        }
        
        public override void Down()
        {
            DropIndex("dbo.User", "unique_Email");
            CreateIndex("dbo.User", "Email", unique: true, name: "unique_Email");
        }
    }
}
