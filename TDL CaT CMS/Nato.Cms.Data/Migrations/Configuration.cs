using System.Data.Entity.Migrations;
using Nato.Cms.Data.Migrations.Operation;

namespace Nato.Cms.Data.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<CmsDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Nato.Cms.Data.CmsDbContext";
            SetSqlGenerator("System.Data.SqlClient", new IdentityChangeMigrationSqlGenerator());
        }

        protected override void Seed(CmsDbContext context)
        {
        }
    }
}
