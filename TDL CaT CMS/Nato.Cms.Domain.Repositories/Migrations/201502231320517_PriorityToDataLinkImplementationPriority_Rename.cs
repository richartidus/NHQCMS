namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PriorityToDataLinkImplementationPriority_Rename : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Priority", newName: "DataLinkImplementationPriority");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.DataLinkImplementationPriority", newName: "Priority");
        }
    }
}
