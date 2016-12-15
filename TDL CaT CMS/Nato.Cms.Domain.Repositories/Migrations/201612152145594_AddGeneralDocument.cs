namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGeneralDocument : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group");
            DropIndex("dbo.ImsDocument", new[] { "TargetSubstructure_Id" });
            CreateTable(
                "dbo.GeneralDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        DocumentNumberGenerationType = c.Int(nullable: false),
                        Date = c.DateTimeOffset(nullable: false, precision: 7),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .Index(t => t.Id);
            
            AddColumn("dbo.Document", "Group_Id", c => c.Int(nullable: false));
            AddColumn("dbo.DocumentType", "RequiresMeeting", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Document", "Group_Id");
            AddForeignKey("dbo.Document", "Group_Id", "dbo.Group", "Id");
            DropColumn("dbo.ImsDocument", "TargetSubstructure_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ImsDocument", "TargetSubstructure_Id", c => c.Int());
            DropForeignKey("dbo.GeneralDocument", "Id", "dbo.Document");
            DropForeignKey("dbo.Document", "Group_Id", "dbo.Group");
            DropIndex("dbo.GeneralDocument", new[] { "Id" });
            DropIndex("dbo.Document", new[] { "Group_Id" });
            DropColumn("dbo.DocumentType", "RequiresMeeting");
            DropColumn("dbo.Document", "Group_Id");
            DropTable("dbo.GeneralDocument");
            CreateIndex("dbo.ImsDocument", "TargetSubstructure_Id");
            AddForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group", "Id");
        }
    }
}
