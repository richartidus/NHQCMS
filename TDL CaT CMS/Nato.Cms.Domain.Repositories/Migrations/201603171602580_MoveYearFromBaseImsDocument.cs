namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MoveYearFromBaseImsDocument : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AC322", "Year", c => c.Int(nullable: false));
            AddColumn("dbo.Imstam", "Year", c => c.Int(nullable: false));
            AddColumn("dbo.Nhqc3sDocument", "Year", c => c.Int(nullable: false));
            DropColumn("dbo.ImsDocument", "Year");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ImsDocument", "Year", c => c.Int(nullable: false));
            DropColumn("dbo.Nhqc3sDocument", "Year");
            DropColumn("dbo.Imstam", "Year");
            DropColumn("dbo.AC322", "Year");
        }
    }
}
