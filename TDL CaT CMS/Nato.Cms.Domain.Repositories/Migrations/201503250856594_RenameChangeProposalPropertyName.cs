namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameChangeProposalPropertyName : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Movement", name: "ChangePropId", newName: "ChangeProposalId");
            RenameIndex(table: "dbo.Movement", name: "IX_ChangePropId", newName: "IX_ChangeProposalId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Movement", name: "IX_ChangeProposalId", newName: "IX_ChangePropId");
            RenameColumn(table: "dbo.Movement", name: "ChangeProposalId", newName: "ChangePropId");
        }
    }
}
