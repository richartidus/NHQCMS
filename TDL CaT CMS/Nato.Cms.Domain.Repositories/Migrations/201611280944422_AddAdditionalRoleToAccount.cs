namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddAdditionalRoleToAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Account", "AdditionalRole", c => c.Int());
        }

        public override void Down()
        {
            DropColumn("dbo.Account", "AdditionalRole");
        }
    }
}
