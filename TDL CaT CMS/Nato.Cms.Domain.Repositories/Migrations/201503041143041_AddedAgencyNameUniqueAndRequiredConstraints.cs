namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedAgencyNameUniqueAndRequiredConstraints : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.NatoAgency", "Name", c => c.String(nullable: false, maxLength: 60));
            CreateIndex("dbo.NatoAgency", "Name", unique: true, name: "unique_Name");
        }
        
        public override void Down()
        {
            DropIndex("dbo.NatoAgency", "unique_Name");
            AlterColumn("dbo.NatoAgency", "Name", c => c.String());
        }
    }
}
