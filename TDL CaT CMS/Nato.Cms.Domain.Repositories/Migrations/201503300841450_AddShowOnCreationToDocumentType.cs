namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddShowOnCreationToDocumentType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentType", "CanCreate", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentType", "CanCreate");
        }
    }
}
