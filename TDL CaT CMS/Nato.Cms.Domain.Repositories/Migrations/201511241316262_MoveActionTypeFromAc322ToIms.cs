namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoveActionTypeFromAc322ToIms : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImsDocument", "ActionType", c => c.Int(nullable: false));
            DropColumn("dbo.AC322", "ActionType");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AC322", "ActionType", c => c.Int(nullable: false));
            DropColumn("dbo.ImsDocument", "ActionType");
        }
    }
}
