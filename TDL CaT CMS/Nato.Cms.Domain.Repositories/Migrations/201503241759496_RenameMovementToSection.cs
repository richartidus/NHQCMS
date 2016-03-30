namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameMovementToSection : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Movement", newName: "Section");
            RenameColumn(table: "dbo.VotingHistory", name: "MovementId", newName: "SectionId");
            RenameIndex(table: "dbo.VotingHistory", name: "IX_MovementId", newName: "IX_SectionId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.VotingHistory", name: "IX_SectionId", newName: "IX_MovementId");
            RenameColumn(table: "dbo.VotingHistory", name: "SectionId", newName: "MovementId");
            RenameTable(name: "dbo.Section", newName: "Movement");
        }
    }
}
