namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNatoAgency : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.NatoAgency",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SeniorNatoBodyId = c.Int(nullable: false),
                        Name = c.String(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NatoBody", t => t.SeniorNatoBodyId)
                .Index(t => t.SeniorNatoBodyId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.NatoAgency", "SeniorNatoBodyId", "dbo.NatoBody");
            DropIndex("dbo.NatoAgency", new[] { "SeniorNatoBodyId" });
            DropTable("dbo.NatoAgency");
        }
    }
}
