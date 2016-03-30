namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAction : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Action",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        Description = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Agenda_Item_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.Agenda_Item_Id)
                .Index(t => t.Agenda_Item_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            DropTable("dbo.Action");
        }
    }
}
