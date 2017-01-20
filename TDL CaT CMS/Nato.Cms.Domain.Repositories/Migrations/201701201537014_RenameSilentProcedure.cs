namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class RenameSilentProcedure : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.BaseActionItem", "SilentProcedure", "SilenceProcedure");
        }

        public override void Down()
        {
            RenameColumn("dbo.BaseActionItem", "SilenceProcedure", "SilentProcedure");
        }
    }
}
