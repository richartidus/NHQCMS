namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModifiedContraintInforcementForFile : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.File", name: "AuthorId", newName: "Author_Id");
            RenameColumn(table: "dbo.File", name: "TypeId", newName: "Type_Id");
            RenameIndex(table: "dbo.File", name: "IX_AuthorId", newName: "IX_Author_Id");
            RenameIndex(table: "dbo.File", name: "IX_TypeId", newName: "IX_Type_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.File", name: "IX_Type_Id", newName: "IX_TypeId");
            RenameIndex(table: "dbo.File", name: "IX_Author_Id", newName: "IX_AuthorId");
            RenameColumn(table: "dbo.File", name: "Type_Id", newName: "TypeId");
            RenameColumn(table: "dbo.File", name: "Author_Id", newName: "AuthorId");
        }
    }
}
