namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNatoBody : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.NatoBody",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ParticipatingEntity", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.NatoBody", "Id", "dbo.ParticipatingEntity");
            DropIndex("dbo.NatoBody", new[] { "Id" });
            DropTable("dbo.NatoBody");
        }
    }
}
