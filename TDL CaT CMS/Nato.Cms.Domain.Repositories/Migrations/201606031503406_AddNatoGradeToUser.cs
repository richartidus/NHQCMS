namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNatoGradeToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "NatoGrade_Id", c => c.Int());
            CreateIndex("dbo.User", "NatoGrade_Id");
            AddForeignKey("dbo.User", "NatoGrade_Id", "dbo.NatoRankTitle", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "NatoGrade_Id", "dbo.NatoRankTitle");
            DropIndex("dbo.User", new[] { "NatoGrade_Id" });
            DropColumn("dbo.User", "NatoGrade_Id");
        }
    }
}
