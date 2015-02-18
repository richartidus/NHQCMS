namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PartcipatingEntityToDocumentOwnerRename : DbMigration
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
