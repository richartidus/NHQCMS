namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SetupApprovalProcess : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentFile", "CurrentFileTypeId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentFile", "CurrentFileTypeId");
        }
    }
}
