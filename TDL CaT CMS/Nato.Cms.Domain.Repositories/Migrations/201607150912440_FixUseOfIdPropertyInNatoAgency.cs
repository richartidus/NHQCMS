namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixUseOfIdPropertyInNatoAgency : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.NatoAgency", name: "SeniorNatoBodyId", newName: "SeniorNatoBody_Id");
            RenameIndex(table: "dbo.NatoAgency", name: "IX_SeniorNatoBodyId", newName: "IX_SeniorNatoBody_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.NatoAgency", name: "IX_SeniorNatoBody_Id", newName: "IX_SeniorNatoBodyId");
            RenameColumn(table: "dbo.NatoAgency", name: "SeniorNatoBody_Id", newName: "SeniorNatoBodyId");
        }
    }
}
