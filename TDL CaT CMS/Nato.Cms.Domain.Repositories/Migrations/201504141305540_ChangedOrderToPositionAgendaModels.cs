namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangedOrderToPositionAgendaModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Action", "Position", c => c.Int(nullable: false));
            AddColumn("dbo.References", "Position", c => c.Int(nullable: false));
            DropColumn("dbo.Action", "Order");
            DropColumn("dbo.References", "Order");
        }
        
        public override void Down()
        {
            AddColumn("dbo.References", "Order", c => c.Int(nullable: false));
            AddColumn("dbo.Action", "Order", c => c.Int(nullable: false));
            DropColumn("dbo.References", "Position");
            DropColumn("dbo.Action", "Position");
        }
    }
}
