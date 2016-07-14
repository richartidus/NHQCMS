namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SetDocumentNumberNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Document", "DocumentNumberBase", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Document", "DocumentNumberBase", c => c.String(nullable: false));
        }
    }
}
