namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPaperAndDocumentType : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ChangeProposal", "FK_dbo.ChangeProposal_dbo.ConfigurationItem_ConfigItemId");
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropIndex("dbo.ChangeProposal", new[] { "ConfigurationItem_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            CreateTable(
                "dbo.DocumentTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        IsDeprecated = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Paper",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .Index(t => t.Id);
            
            AddColumn("dbo.Document", "Type_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.ChangeProposal", "TargetEdition_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.Document", "Type_Id");
            CreateIndex("dbo.ChangeProposal", "TargetEdition_Id");
            AddForeignKey("dbo.Document", "Type_Id", "dbo.DocumentTypes", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition", "Id", cascadeDelete: true);
            DropColumn("dbo.ChangeProposal", "ConfigurationItem_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChangeProposal", "ConfigurationItem_Id", c => c.Int(nullable: false));
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.Paper", "Id", "dbo.Document");
            DropForeignKey("dbo.Document", "Type_Id", "dbo.DocumentTypes");
            DropIndex("dbo.Paper", new[] { "Id" });
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            DropIndex("dbo.Document", new[] { "Type_Id" });
            AlterColumn("dbo.ChangeProposal", "TargetEdition_Id", c => c.Int());
            DropColumn("dbo.Document", "Type_Id");
            DropTable("dbo.Paper");
            DropTable("dbo.DocumentTypes");
            CreateIndex("dbo.ChangeProposal", "TargetEdition_Id");
            CreateIndex("dbo.ChangeProposal", "ConfigurationItem_Id");
            AddForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition", "Id");
            AddForeignKey("dbo.ChangeProposal", "ConfigurationItem_Id", "dbo.ConfigurationItem", "Id", name: "FK_dbo.ChangeProposal_dbo.ConfigurationItem_ConfigItemId", cascadeDelete: true);
        }
    }
}
