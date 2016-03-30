namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameFileBaseAndFileRevision : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.FileRevision", newName: "Revision");
            RenameTable(name: "dbo.FileBase", newName: "File");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.File", newName: "FileBase");
            RenameTable(name: "dbo.Revision", newName: "FileRevision");
        }
    }
}
