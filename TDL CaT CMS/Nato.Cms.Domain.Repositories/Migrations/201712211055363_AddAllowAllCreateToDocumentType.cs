namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddAllowAllCreateToDocumentType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentType", "AllowAllCreate", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.DocumentType", "AllowAllCreate");
        }
    }
}
