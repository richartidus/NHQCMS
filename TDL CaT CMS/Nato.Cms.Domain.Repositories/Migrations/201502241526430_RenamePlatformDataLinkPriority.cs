namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenamePlatformDataLinkPriority : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.PlatformDataLinkPriority", newName: "DataLinkImplementationDetail");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.DataLinkImplementationDetail", newName: "PlatformDataLinkPriority");
        }
    }
}
