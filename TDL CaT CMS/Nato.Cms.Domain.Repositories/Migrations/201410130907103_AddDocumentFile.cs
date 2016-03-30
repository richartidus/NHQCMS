namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 400),
                        UploadedTime = c.DateTime(nullable: false),
                        AcceptedTime = c.DateTime(nullable: false),
                        Status = c.Byte(nullable: false),
                        RevisionNumber = c.Int(nullable: false),
                        Classification_Id = c.Int(),
                        Releasability_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classification", t => t.Classification_Id)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id)
                .Index(t => t.Name, unique: true, name: "unique_Name")
                .Index(t => t.Classification_Id)
                .Index(t => t.Releasability_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentFile", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.DocumentFile", "Classification_Id", "dbo.Classification");
            DropIndex("dbo.DocumentFile", new[] { "Releasability_Id" });
            DropIndex("dbo.DocumentFile", new[] { "Classification_Id" });
            DropIndex("dbo.DocumentFile", "unique_Name");
            DropTable("dbo.DocumentFile");
        }
    }
}
