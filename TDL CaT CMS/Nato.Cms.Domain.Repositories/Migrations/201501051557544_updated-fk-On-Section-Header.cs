namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedfkOnSectionHeader : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.SectionHeader", name: "Meeting_Id", newName: "Number");
            RenameIndex(table: "dbo.SectionHeader", name: "IX_Meeting_Id", newName: "IX_Number");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.SectionHeader", name: "IX_Number", newName: "IX_Meeting_Id");
            RenameColumn(table: "dbo.SectionHeader", name: "Number", newName: "Meeting_Id");
        }
    }
}
