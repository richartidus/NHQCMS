namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Agenda : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Agenda",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        SectionHeaderIds_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SectionHeader", t => t.SectionHeaderIds_Id, cascadeDelete: true)
                .Index(t => t.SectionHeaderIds_Id);
            
            CreateTable(
                "dbo.SectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Meeting_Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        Use_Next_Agenda = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .Index(t => t.Meeting_Id);
            
            CreateTable(
                "dbo.AgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        Use_Next_Agenda = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Agenda", "SectionHeaderIds_Id", "dbo.SectionHeader");
            DropForeignKey("dbo.SectionHeader", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.SectionHeader", new[] { "Meeting_Id" });
            DropIndex("dbo.Agenda", new[] { "SectionHeaderIds_Id" });
            DropTable("dbo.AgendaItem");
            DropTable("dbo.SectionHeader");
            DropTable("dbo.Agenda");
        }
    }
}
