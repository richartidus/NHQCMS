namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRankTitleEnumToNatoRankTitle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.NatoRankTitle", "RankOrTitle", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.NatoRankTitle", "RankOrTitle");
        }
    }
}
