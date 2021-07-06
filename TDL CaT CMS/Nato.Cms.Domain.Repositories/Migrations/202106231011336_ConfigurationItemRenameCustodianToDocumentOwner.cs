namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfigurationItemRenameCustodianToDocumentOwner : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ConfigurationItem", name: "Custodian_Id", newName: "DocumentOwner_Id");
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_Custodian_Id", newName: "IX_DocumentOwner_Id");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ConfigurationItem", name: "IX_DocumentOwner_Id", newName: "IX_Custodian_Id");
            RenameColumn(table: "dbo.ConfigurationItem", name: "DocumentOwner_Id", newName: "Custodian_Id");
        }
    }
}
