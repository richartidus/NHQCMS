namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNationalCode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChangeProposal", "NationalCode", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ChangeProposal", "NationalCode");
        }
    }
}
