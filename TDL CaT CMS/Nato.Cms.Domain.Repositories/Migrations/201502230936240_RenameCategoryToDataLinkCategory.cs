namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameCategoryToDataLinkCategory : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Category", newName: "DataLinkCategories");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.DataLinkCategories", newName: "Category");
        }
    }
}
