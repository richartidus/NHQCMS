namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenamePartcipatingEntities : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ParticipatingEntity", newName: "DocumentOwner");
            DropColumn("dbo.DocumentOwner", "Type");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentOwner", "Type", c => c.Byte(nullable: false));
            RenameTable(name: "dbo.DocumentOwner", newName: "ParticipatingEntity");
        }
    }
}
