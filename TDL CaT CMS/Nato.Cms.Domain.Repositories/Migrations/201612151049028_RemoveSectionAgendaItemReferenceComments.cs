namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSectionAgendaItemReferenceComments : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.RecordAgendaItemComment", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordReferenceComment", "RecordReference_Id", "dbo.RecordReference");
            DropForeignKey("dbo.RecordSectionHeaderComment", "RecordSectionHeader_Id", "dbo.RecordSectionHeader");
            DropIndex("dbo.RecordAgendaItemComment", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordReferenceComment", new[] { "RecordReference_Id" });
            DropIndex("dbo.RecordSectionHeaderComment", new[] { "RecordSectionHeader_Id" });
            DropTable("dbo.RecordAgendaItemComment");
            DropTable("dbo.RecordReferenceComment");
            DropTable("dbo.RecordSectionHeaderComment");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.RecordSectionHeaderComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RecordReferenceComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordReference_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RecordAgendaItemComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.RecordSectionHeaderComment", "RecordSectionHeader_Id");
            CreateIndex("dbo.RecordReferenceComment", "RecordReference_Id");
            CreateIndex("dbo.RecordAgendaItemComment", "RecordAgendaItem_Id");
            AddForeignKey("dbo.RecordSectionHeaderComment", "RecordSectionHeader_Id", "dbo.RecordSectionHeader", "Id", cascadeDelete: true);
            AddForeignKey("dbo.RecordReferenceComment", "RecordReference_Id", "dbo.RecordReference", "Id");
            AddForeignKey("dbo.RecordAgendaItemComment", "RecordAgendaItem_Id", "dbo.RecordAgendaItem", "Id", cascadeDelete: true);
        }
    }
}
