namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RenamedActionItemActionDescription : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.BaseActionItem", "Action", "Description");
        }

        public override void Down()
        {
            RenameColumn("dbo.BaseActionItem", "Description", "Action");
        }
    }
}
