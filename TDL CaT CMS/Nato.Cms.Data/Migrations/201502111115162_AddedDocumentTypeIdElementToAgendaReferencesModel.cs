namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedDocumentTypeIdElementToAgendaReferencesModel : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.References", "DocumentId", "dbo.Document");
            CreateTable(
                "dbo.Action",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Agenda_Item_Id = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                        Description = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.Agenda_Item_Id, cascadeDelete: true)
                .Index(t => t.Agenda_Item_Id);
            
            AddColumn("dbo.References", "DocumentTypeId", c => c.Int(nullable: false));
            CreateIndex("dbo.References", "DocumentTypeId");
            AddForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType", "Id", cascadeDelete: true);
            AddForeignKey("dbo.References", "DocumentId", "dbo.FileRevision", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.References", "DocumentId", "dbo.FileRevision");
            DropForeignKey("dbo.References", "DocumentTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropIndex("dbo.References", new[] { "DocumentTypeId" });
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            DropColumn("dbo.References", "DocumentTypeId");
            DropTable("dbo.Action");
            AddForeignKey("dbo.References", "DocumentId", "dbo.Document", "Id", cascadeDelete: true);
        }
    }
}
