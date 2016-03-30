namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removedagendamodel : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Agenda", "SectionHeaderIds_Id", "dbo.SectionHeader");
            DropIndex("dbo.Agenda", new[] { "SectionHeaderIds_Id" });
            DropTable("dbo.Agenda");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Agenda",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        SectionHeaderIds_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Agenda", "SectionHeaderIds_Id");
            AddForeignKey("dbo.Agenda", "SectionHeaderIds_Id", "dbo.SectionHeader", "Id", cascadeDelete: true);
        }
    }
}
