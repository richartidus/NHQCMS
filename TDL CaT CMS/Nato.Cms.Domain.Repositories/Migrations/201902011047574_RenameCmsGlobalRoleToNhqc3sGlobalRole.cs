namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameCmsGlobalRoleToNhqc3sGlobalRole : DbMigration
    {
        public override void Up()
        {
            //RenameTable(name: "dbo.CmsGlobalRole", newName: "Nhqc3sGlobalRole");
        }
        
        public override void Down()
        {
            //RenameTable(name: "dbo.Nhqc3sGlobalRole", newName: "CmsGlobalRole");
        }
    }
}
