namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPaperDocumentTypeAbbreviations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentType", "PaperTypeAbbreviaton", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentType", "PaperTypeAbbreviaton");
        }
    }
}
