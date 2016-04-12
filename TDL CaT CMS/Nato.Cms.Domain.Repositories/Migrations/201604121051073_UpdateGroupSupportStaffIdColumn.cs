namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateGroupSupportStaffIdColumn : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Group", name: "SupportStaffId", newName: "SupportStaff_Id");
            RenameIndex(table: "dbo.Group", name: "IX_SupportStaffId", newName: "IX_SupportStaff_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.Group", name: "IX_SupportStaff_Id", newName: "IX_SupportStaffId");
            RenameColumn(table: "dbo.Group", name: "SupportStaff_Id", newName: "SupportStaffId");
        }
    }
}
