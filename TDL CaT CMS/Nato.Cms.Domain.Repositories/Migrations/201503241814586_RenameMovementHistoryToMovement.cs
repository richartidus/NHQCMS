namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameMovementHistoryToMovement : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.MovementHistory", newName: "Movement");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Movement", newName: "MovementHistory");
        }
    }
}
