namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOfficeSymbolToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User", "OfficeSymbol_Id", c => c.Int());
            CreateIndex("dbo.User", "OfficeSymbol_Id");
            AddForeignKey("dbo.User", "OfficeSymbol_Id", "dbo.OfficeSymbol", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropIndex("dbo.User", new[] { "OfficeSymbol_Id" });
            DropColumn("dbo.User", "OfficeSymbol_Id");
        }
    }
}
