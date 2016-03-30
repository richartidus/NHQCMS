namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeNatoRankTitleMaxLength : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.NatoRankTitle", "unique_Name");
            AlterColumn("dbo.NatoRankTitle", "Name", c => c.String(nullable: false, maxLength: 12));
            CreateIndex("dbo.NatoRankTitle", "Name", unique: true, name: "unique_Name");
        }
        
        public override void Down()
        {
            DropIndex("dbo.NatoRankTitle", "unique_Name");
            AlterColumn("dbo.NatoRankTitle", "Name", c => c.String(nullable: false, maxLength: 5));
            CreateIndex("dbo.NatoRankTitle", "Name", unique: true, name: "unique_Name");
        }
    }
}
