namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AdditionaChangeProposalPropertiesAndEntityTidyUp : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Document", name: "DocTypeId", newName: "DocumentTypeId");
            RenameColumn(table: "dbo.ChangeProposal", name: "ConfigItemId", newName: "ConfigurationItemId");
            RenameColumn(table: "dbo.CommentSheet", name: "ChangePropId", newName: "ChangeProposalId");
            RenameIndex(table: "dbo.Document", name: "IX_DocTypeId", newName: "IX_DocumentTypeId");
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ConfigItemId", newName: "IX_ConfigurationItemId");
            RenameIndex(table: "dbo.CommentSheet", name: "IX_ChangePropId", newName: "IX_ChangeProposalId");
            AddColumn("dbo.ChangeProposal", "Number", c => c.Int(nullable: false));
            AddColumn("dbo.ChangeProposal", "CoordinatedImplementationRequired", c => c.Boolean(nullable: false));
            AddColumn("dbo.ChangeProposal", "NatoEffectiveDate", c => c.DateTime());
            DropColumn("dbo.ChangeProposal", "ChangeProposalNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChangeProposal", "ChangeProposalNumber", c => c.Int(nullable: false));
            DropColumn("dbo.ChangeProposal", "NatoEffectiveDate");
            DropColumn("dbo.ChangeProposal", "CoordinatedImplementationRequired");
            DropColumn("dbo.ChangeProposal", "Number");
            RenameIndex(table: "dbo.CommentSheet", name: "IX_ChangeProposalId", newName: "IX_ChangePropId");
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ConfigurationItemId", newName: "IX_ConfigItemId");
            RenameIndex(table: "dbo.Document", name: "IX_DocumentTypeId", newName: "IX_DocTypeId");
            RenameColumn(table: "dbo.CommentSheet", name: "ChangeProposalId", newName: "ChangePropId");
            RenameColumn(table: "dbo.ChangeProposal", name: "ConfigurationItemId", newName: "ConfigItemId");
            RenameColumn(table: "dbo.Document", name: "DocumentTypeId", newName: "DocTypeId");
        }
    }
}
