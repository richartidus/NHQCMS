namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupParentIdProperty : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Group", name: "Parent_Id", newName: "ParentId");
            RenameIndex(table: "dbo.Group", name: "IX_Parent_Id", newName: "IX_ParentId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Group", name: "IX_ParentId", newName: "IX_Parent_Id");
            RenameColumn(table: "dbo.Group", name: "ParentId", newName: "Parent_Id");
        }
    }
}
