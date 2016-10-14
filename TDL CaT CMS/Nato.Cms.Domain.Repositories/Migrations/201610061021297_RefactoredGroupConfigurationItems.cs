namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RefactoredGroupConfigurationItems : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.Group", name: "ParentId", newName: "Parent_Id");
            RenameColumn(table: "dbo.ConfigurationItem", name: "CustodianId", newName: "Custodian_Id");
            RenameColumn(table: "dbo.ConfigurationItemEdition", name: "ConfigurationItemId", newName: "ConfigurationItem_Id");
            RenameColumn(table: "dbo.ConfigurationItem", name: "GroupId", newName: "Group_Id");
            RenameIndex(table: "dbo.Group", name: "IX_ParentId", newName: "IX_Parent_Id");
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_CustodianId", newName: "IX_Custodian_Id");
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_GroupId", newName: "IX_Group_Id");
            RenameIndex(table: "dbo.ConfigurationItemEdition", name: "IX_ConfigurationItemId", newName: "IX_ConfigurationItem_Id");
            DropColumn("dbo.Group", "Discriminator");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Group", "Discriminator", c => c.String(nullable: false, maxLength: 128));
            RenameIndex(table: "dbo.ConfigurationItemEdition", name: "IX_ConfigurationItem_Id", newName: "IX_ConfigurationItemId");
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_Group_Id", newName: "IX_GroupId");
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_Custodian_Id", newName: "IX_CustodianId");
            RenameIndex(table: "dbo.Group", name: "IX_Parent_Id", newName: "IX_ParentId");
            RenameColumn(table: "dbo.ConfigurationItem", name: "Group_Id", newName: "GroupId");
            RenameColumn(table: "dbo.ConfigurationItemEdition", name: "ConfigurationItem_Id", newName: "ConfigurationItemId");
            RenameColumn(table: "dbo.ConfigurationItem", name: "Custodian_Id", newName: "CustodianId");
            RenameColumn(table: "dbo.Group", name: "Parent_Id", newName: "ParentId");
        }
    }
}
