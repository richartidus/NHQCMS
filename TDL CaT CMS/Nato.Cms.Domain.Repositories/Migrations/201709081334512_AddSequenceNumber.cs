namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSequenceNumber : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Document", "SequenceNumber", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Document", "SequenceNumber");
        }
    }
}
