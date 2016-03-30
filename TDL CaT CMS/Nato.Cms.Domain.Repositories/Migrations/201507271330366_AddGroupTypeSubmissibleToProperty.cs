namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupTypeSubmissibleToProperty : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentType", "GroupTypeSubmissibleTo", c => c.Byte(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentType", "GroupTypeSubmissibleTo");
        }
    }
}
