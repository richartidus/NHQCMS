namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeProposalGroups : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChangeProposalGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupNumber = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.ChangeProposal", "ChangeProposalGroupBase_Id", c => c.Int());
            AddColumn("dbo.CommentSheet", "ChangeProposalGroupBase_Id", c => c.Int());
            CreateIndex("dbo.ChangeProposal", "ChangeProposalGroupBase_Id");
            CreateIndex("dbo.CommentSheet", "ChangeProposalGroupBase_Id");
            AddForeignKey("dbo.ChangeProposal", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup", "Id");
            AddForeignKey("dbo.CommentSheet", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CommentSheet", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup");
            DropForeignKey("dbo.ChangeProposal", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup");
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposalGroupBase_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ChangeProposalGroupBase_Id" });
            DropColumn("dbo.CommentSheet", "ChangeProposalGroupBase_Id");
            DropColumn("dbo.ChangeProposal", "ChangeProposalGroupBase_Id");
            DropTable("dbo.ChangeProposalGroup");
        }
    }
}
