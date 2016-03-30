namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfigureCPGroupProperty : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ChangeProposal", name: "ChangeProposalGroupBase_Id", newName: "ChangeProposalGroup_Id");
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ChangeProposalGroupBase_Id", newName: "IX_ChangeProposalGroup_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ChangeProposal", name: "IX_ChangeProposalGroup_Id", newName: "IX_ChangeProposalGroupBase_Id");
            RenameColumn(table: "dbo.ChangeProposal", name: "ChangeProposalGroup_Id", newName: "ChangeProposalGroupBase_Id");
        }
    }
}
