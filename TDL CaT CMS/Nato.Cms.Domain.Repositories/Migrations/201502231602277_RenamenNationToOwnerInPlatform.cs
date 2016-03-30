namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenamenNationToOwnerInPlatform : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Platform", name: "NationId", newName: "OwnerId");
            RenameIndex(table: "dbo.Platform", name: "IX_NationId", newName: "IX_OwnerId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Platform", name: "IX_OwnerId", newName: "IX_NationId");
            RenameColumn(table: "dbo.Platform", name: "OwnerId", newName: "NationId");
        }
    }
}
