namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeMovementsToVirtuals : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Movement", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.Movement", "SectionId", "dbo.Section");
            DropIndex("dbo.Movement", new[] { "ChangeProposalId" });
            DropIndex("dbo.Movement", new[] { "SectionId" });
            DropIndex("dbo.Movement", new[] { "MeetingId" });
            RenameColumn(table: "dbo.Movement", name: "ChangeProposalId", newName: "ChangeProposal_Id");
            RenameColumn(table: "dbo.Movement", name: "MeetingId", newName: "Meeting_Id");
            RenameColumn(table: "dbo.Movement", name: "SectionId", newName: "Section_Id");
            AlterColumn("dbo.Movement", "ChangeProposal_Id", c => c.Int());
            AlterColumn("dbo.Movement", "Section_Id", c => c.Int());
            AlterColumn("dbo.Movement", "Meeting_Id", c => c.Int());
            CreateIndex("dbo.Movement", "ChangeProposal_Id");
            CreateIndex("dbo.Movement", "Meeting_Id");
            CreateIndex("dbo.Movement", "Section_Id");
            AddForeignKey("dbo.Movement", "Meeting_Id", "dbo.Meeting", "Id");
            AddForeignKey("dbo.Movement", "Section_Id", "dbo.Section", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Movement", "Section_Id", "dbo.Section");
            DropForeignKey("dbo.Movement", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.Movement", new[] { "Section_Id" });
            DropIndex("dbo.Movement", new[] { "Meeting_Id" });
            DropIndex("dbo.Movement", new[] { "ChangeProposal_Id" });
            AlterColumn("dbo.Movement", "Meeting_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.Movement", "Section_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.Movement", "ChangeProposal_Id", c => c.Int(nullable: false));
            RenameColumn(table: "dbo.Movement", name: "Section_Id", newName: "SectionId");
            RenameColumn(table: "dbo.Movement", name: "Meeting_Id", newName: "MeetingId");
            RenameColumn(table: "dbo.Movement", name: "ChangeProposal_Id", newName: "ChangeProposalId");
            CreateIndex("dbo.Movement", "MeetingId");
            CreateIndex("dbo.Movement", "SectionId");
            CreateIndex("dbo.Movement", "ChangeProposalId");
            AddForeignKey("dbo.Movement", "SectionId", "dbo.Section", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Movement", "MeetingId", "dbo.Meeting", "Id", cascadeDelete: true);
        }
    }
}
