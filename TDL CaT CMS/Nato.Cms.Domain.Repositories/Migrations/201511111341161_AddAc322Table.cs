namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAc322Table : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AC322",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ActionOfficer_Id = c.Int(),
                        SourceSubstructure_Id = c.Int(),
                        Year = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                        SubType = c.Int(nullable: false),
                        EndOfCommentOrSilence = c.DateTime(nullable: false),
                        ActionSheetRequired = c.Boolean(nullable: false),
                        ActionType = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .ForeignKey("dbo.User", t => t.ActionOfficer_Id)
                .ForeignKey("dbo.Group", t => t.SourceSubstructure_Id)
                .Index(t => t.Id)
                .Index(t => t.ActionOfficer_Id)
                .Index(t => t.SourceSubstructure_Id);
            
            AddColumn("dbo.ImsDocument", "OriginatingUser_Id", c => c.Int());
            AddColumn("dbo.ImsDocument", "Owner_Id", c => c.Int());
            AddColumn("dbo.ImsDocument", "TargetSubstructure_Id", c => c.Int());
            AddColumn("dbo.ImsDocument", "FrenchTranslationRequired", c => c.Boolean(nullable: false));
            AddColumn("dbo.ImsDocument", "Remarks", c => c.String());
            AddColumn("dbo.ImsDocument", "Addressee", c => c.String());
            CreateIndex("dbo.ImsDocument", "OriginatingUser_Id");
            CreateIndex("dbo.ImsDocument", "Owner_Id");
            CreateIndex("dbo.ImsDocument", "TargetSubstructure_Id");
            AddForeignKey("dbo.ImsDocument", "OriginatingUser_Id", "dbo.User", "Id");
            AddForeignKey("dbo.ImsDocument", "Owner_Id", "dbo.Community", "Id");
            AddForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "SourceSubstructure_Id", "dbo.Group");
            DropForeignKey("dbo.AC322", "ActionOfficer_Id", "dbo.User");
            DropForeignKey("dbo.AC322", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group");
            DropForeignKey("dbo.ImsDocument", "Owner_Id", "dbo.Community");
            DropForeignKey("dbo.ImsDocument", "OriginatingUser_Id", "dbo.User");
            DropIndex("dbo.AC322", new[] { "SourceSubstructure_Id" });
            DropIndex("dbo.AC322", new[] { "ActionOfficer_Id" });
            DropIndex("dbo.AC322", new[] { "Id" });
            DropIndex("dbo.ImsDocument", new[] { "TargetSubstructure_Id" });
            DropIndex("dbo.ImsDocument", new[] { "Owner_Id" });
            DropIndex("dbo.ImsDocument", new[] { "OriginatingUser_Id" });
            DropColumn("dbo.ImsDocument", "Addressee");
            DropColumn("dbo.ImsDocument", "Remarks");
            DropColumn("dbo.ImsDocument", "FrenchTranslationRequired");
            DropColumn("dbo.ImsDocument", "TargetSubstructure_Id");
            DropColumn("dbo.ImsDocument", "Owner_Id");
            DropColumn("dbo.ImsDocument", "OriginatingUser_Id");
            DropTable("dbo.AC322");
        }
    }
}
