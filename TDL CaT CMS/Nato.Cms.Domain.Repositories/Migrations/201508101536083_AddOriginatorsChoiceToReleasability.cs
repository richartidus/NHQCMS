namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOriginatorsChoiceToReleasability : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Releasability", "OriginatorsChoice", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Releasability", "OriginatorsChoice");
        }
    }
}
