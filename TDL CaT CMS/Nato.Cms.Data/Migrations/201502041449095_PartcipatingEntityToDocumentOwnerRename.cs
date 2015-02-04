namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PartcipatingEntityToDocumentOwnerRename : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ParticipatingEntity", newName: "DocumentOwner");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.DocumentOwner", newName: "ParticipatingEntity");
        }
    }
}
