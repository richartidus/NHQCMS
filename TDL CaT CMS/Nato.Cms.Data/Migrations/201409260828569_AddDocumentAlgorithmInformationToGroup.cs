namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDocumentAlgorithmInformationToGroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Group", "DocumentNumberAlgorithm", c => c.Byte(nullable: false));
            AddColumn("dbo.Group", "DocumentPrefix", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Group", "DocumentPrefix");
            DropColumn("dbo.Group", "DocumentNumberAlgorithm");
        }
    }
}
