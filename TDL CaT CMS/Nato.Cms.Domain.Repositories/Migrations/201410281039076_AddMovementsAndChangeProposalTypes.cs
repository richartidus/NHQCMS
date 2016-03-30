namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMovementsAndChangeProposalTypes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Movement",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 1),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.ChangeProposal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocFileId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentFile", t => t.DocFileId, cascadeDelete: true)
                .Index(t => t.DocFileId, unique: true, name: "unique_DocFileId");
            
            CreateTable(
                "dbo.MovementHistory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChangePropId = c.Int(nullable: false),
                        MovementId = c.Int(nullable: false),
                        MovedTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangePropId, cascadeDelete: true)
                .ForeignKey("dbo.Movement", t => t.MovementId, cascadeDelete: true)
                .Index(t => t.ChangePropId)
                .Index(t => t.MovementId);
            
            AddColumn("dbo.DocumentFile", "Location", c => c.String(nullable: false, maxLength: 400));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MovementHistory", "MovementId", "dbo.Movement");
            DropForeignKey("dbo.MovementHistory", "ChangePropId", "dbo.ChangeProposal");
            DropForeignKey("dbo.ChangeProposal", "DocFileId", "dbo.DocumentFile");
            DropIndex("dbo.MovementHistory", new[] { "MovementId" });
            DropIndex("dbo.MovementHistory", new[] { "ChangePropId" });
            DropIndex("dbo.ChangeProposal", "unique_DocFileId");
            DropIndex("dbo.Movement", "unique_Name");
            DropColumn("dbo.DocumentFile", "Location");
            DropTable("dbo.MovementHistory");
            DropTable("dbo.ChangeProposal");
            DropTable("dbo.Movement");
        }
    }
}
