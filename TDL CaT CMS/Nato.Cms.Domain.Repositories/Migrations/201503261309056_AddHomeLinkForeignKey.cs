namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddHomeLinkForeignKey : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.HomeGroupLinkModels", name: "HomeGroupModel_Id", newName: "HomeGroupModelID");
            RenameIndex(table: "dbo.HomeGroupLinkModels", name: "IX_HomeGroupModel_Id", newName: "IX_HomeGroupModelID");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.HomeGroupLinkModels", name: "IX_HomeGroupModelID", newName: "IX_HomeGroupModel_Id");
            RenameColumn(table: "dbo.HomeGroupLinkModels", name: "HomeGroupModelID", newName: "HomeGroupModel_Id");
        }
    }
}
