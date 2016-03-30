namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CorrectPropertyNames : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Movement", name: "MovementId", newName: "SectionId");
            RenameIndex(table: "dbo.Movement", name: "IX_MovementId", newName: "IX_SectionId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Movement", name: "IX_SectionId", newName: "IX_MovementId");
            RenameColumn(table: "dbo.Movement", name: "SectionId", newName: "MovementId");
        }
    }
}
