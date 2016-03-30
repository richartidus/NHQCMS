namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRequiredContraintFromGroupTypeSubmissibleTo : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DocumentType", "GroupTypeSubmissibleTo", c => c.Byte());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DocumentType", "GroupTypeSubmissibleTo", c => c.Byte(nullable: false));
        }
    }
}
