namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMovementOrderToMovementTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Movement", "MovementOrder", c => c.Int(nullable: false));
            CreateIndex("dbo.Movement", "MovementOrder", unique: true, name: "unique_order");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Movement", "unique_order");
            DropColumn("dbo.Movement", "MovementOrder");
        }
    }
}
