namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDiscriminatorColumnToGroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Group", "Discriminator", c => c.String(nullable: false, maxLength: 128));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Group", "Discriminator");
        }
    }
}
