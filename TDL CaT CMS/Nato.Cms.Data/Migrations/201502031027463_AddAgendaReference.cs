namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAgendaReference : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity");
            DropIndex("dbo.Meeting", new[] { "HostId" });
            CreateTable(
                "dbo.References",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        AgendaItemId = c.Int(nullable: false),
                        DocumentId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItemId, cascadeDelete: true)
                .ForeignKey("dbo.Document", t => t.DocumentId, cascadeDelete: true)
                .Index(t => t.AgendaItemId)
                .Index(t => t.DocumentId);
            
            AlterColumn("dbo.Meeting", "HostId", c => c.Int());
            CreateIndex("dbo.Meeting", "HostId");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity");
            DropForeignKey("dbo.References", "DocumentId", "dbo.Document");
            DropForeignKey("dbo.References", "AgendaItemId", "dbo.AgendaItem");
            DropIndex("dbo.References", new[] { "DocumentId" });
            DropIndex("dbo.References", new[] { "AgendaItemId" });
            DropIndex("dbo.Meeting", new[] { "HostId" });
            AlterColumn("dbo.Meeting", "HostId", c => c.Int(nullable: false));
            DropTable("dbo.References");
            CreateIndex("dbo.Meeting", "HostId");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity", "Id", cascadeDelete: true);
        }
    }
}
