using System.Data.Entity.Migrations;
using Nato.Cms.Domain.Repositories.Migrations.Operation;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<CmsDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Nato.Cms.Domain.Repositories.CmsDbContext";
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

            context.Set<OfficeSymbol>().AddOrUpdate(
                symbol => symbol.Id,
                new OfficeSymbol("CMC", 1),
                new OfficeSymbol("CMC-DCMC", 2),
                new OfficeSymbol("IMS-OPS", 3),
                new OfficeSymbol("IMS-O&P-COB", 4),
                new OfficeSymbol("IMS-O&P-DD", 5),
                new OfficeSymbol("IMAS-CS-CPPB-P&PS", 6),
                new OfficeSymbol("IMS-L&R-I&FB-FS", 7),
                new OfficeSymbol("IMS-L&R-I&FB-IS", 8),
                new OfficeSymbol("IMS-L&R-MB-PES", 9),
                new OfficeSymbol("IMS-EXCO", 10),
                new OfficeSymbol("IMS-INT-DSS", 11),
                new OfficeSymbol("IMS-L&R-MED", 12),
                new OfficeSymbol("IMS-DGIMS", 13),
                new OfficeSymbol("IMS-CMC", 14),
                new OfficeSymbol("NHQC3S-EXCO", 15),
                new OfficeSymbol("NHQC3S-ISB", 16),
                new OfficeSymbol("NHQC3S-SC3IB", 17),
                new OfficeSymbol("NHQC3S-IACDB", 18),
                new OfficeSymbol("NHQC3S-ORPB", 19),
                new OfficeSymbol("NHQC3S-PPAB", 20));
        }
    }
}
