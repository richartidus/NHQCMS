namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddArchived : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Nation", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Community", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Releasability", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Classification", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Group", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItem", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.ConfigurationItemEdition", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Meeting", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.DocumentNumberComponentOrdering", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.DocumentType", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.FileTypes", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.DocumentFile", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.NatoRankTitle", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Service", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.User", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Movement", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.ChangeProposal", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.MovementHistory", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.RevisionHistory", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.CommentSheet", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.MultiLinkDocuments", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.MultiDocumentsDocumentFileLink", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Account", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Notification", "Archived", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Notification", "Archived");
            DropColumn("dbo.Account", "Archived");
            DropColumn("dbo.MultiDocumentsDocumentFileLink", "Archived");
            DropColumn("dbo.MultiLinkDocuments", "Archived");
            DropColumn("dbo.CommentSheet", "Archived");
            DropColumn("dbo.RevisionHistory", "Archived");
            DropColumn("dbo.MovementHistory", "Archived");
            DropColumn("dbo.ChangeProposal", "Archived");
            DropColumn("dbo.Movement", "Archived");
            DropColumn("dbo.User", "Archived");
            DropColumn("dbo.Service", "Archived");
            DropColumn("dbo.NatoRankTitle", "Archived");
            DropColumn("dbo.DocumentFile", "Archived");
            DropColumn("dbo.FileTypes", "Archived");
            DropColumn("dbo.DocumentType", "Archived");
            DropColumn("dbo.DocumentNumberComponentOrdering", "Archived");
            DropColumn("dbo.Meeting", "Archived");
            DropColumn("dbo.ConfigurationItemEdition", "Archived");
            DropColumn("dbo.ConfigurationItem", "Archived");
            DropColumn("dbo.Group", "Archived");
            DropColumn("dbo.Classification", "Archived");
            DropColumn("dbo.Releasability", "Archived");
            DropColumn("dbo.Community", "Archived");
            DropColumn("dbo.Nation", "Archived");
        }
    }
}
