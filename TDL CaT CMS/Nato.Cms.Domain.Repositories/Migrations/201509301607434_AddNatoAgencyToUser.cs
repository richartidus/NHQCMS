namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNatoAgencyToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "NatoAgency_Id", c => c.Int());
            CreateIndex("dbo.User", "NatoAgency_Id");
            AddForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency");
            DropIndex("dbo.User", new[] { "NatoAgency_Id" });
            DropColumn("dbo.User", "NatoAgency_Id");
        }
    }
}
