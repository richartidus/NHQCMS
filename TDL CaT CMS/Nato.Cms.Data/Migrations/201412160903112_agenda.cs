namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class agenda : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Agenda",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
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
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        Use_Next_Agenda = c.Boolean(nullable: false),
                        AgendaItemIds_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItemIds_Id, cascadeDelete: true)
                .Index(t => t.AgendaItemIds_Id);
            
            CreateTable(
                "dbo.AgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Position = c.Int(nullable: false),
                        Use_Next_Agenda = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Agenda", "SectionHeaderIds_Id", "dbo.SectionHeader");
            DropForeignKey("dbo.SectionHeader", "AgendaItemIds_Id", "dbo.AgendaItem");
            DropIndex("dbo.SectionHeader", new[] { "AgendaItemIds_Id" });
            DropIndex("dbo.Agenda", new[] { "SectionHeaderIds_Id" });
            DropTable("dbo.AgendaItem");
            DropTable("dbo.SectionHeader");
            DropTable("dbo.Agenda");
        }
    }
}
