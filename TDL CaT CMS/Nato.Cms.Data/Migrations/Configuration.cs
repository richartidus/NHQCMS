using System.Data.Entity.Migrations;
using Nato.Cms.Data.Migrations.Operation;
using Nato.Cms.Models.Domain;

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
            // Add initial Military Services to DB.
            context.Set<MilitaryService>().AddOrUpdate(
                service => service.Id,
                new MilitaryService("Air Force", "AR", 1),
                new MilitaryService("Armed Forces", "AF", 2),
                new MilitaryService("Coast Guard", "CG", 3),
                new MilitaryService("Marine", "MA", 4),
                new MilitaryService("Navy", "NA", 5));
        }
    }
}
