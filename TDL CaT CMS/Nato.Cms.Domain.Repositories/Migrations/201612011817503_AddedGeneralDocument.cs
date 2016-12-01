namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedGeneralDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GeneralDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Group_Id = c.Int(),
                        Date = c.DateTimeOffset(nullable: false, precision: 7),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .ForeignKey("dbo.Group", t => t.Group_Id)
                .Index(t => t.Id)
                .Index(t => t.Group_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GeneralDocument", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.GeneralDocument", "Id", "dbo.Document");
            DropIndex("dbo.GeneralDocument", new[] { "Group_Id" });
            DropIndex("dbo.GeneralDocument", new[] { "Id" });
            DropTable("dbo.GeneralDocument");
        }
    }
}
