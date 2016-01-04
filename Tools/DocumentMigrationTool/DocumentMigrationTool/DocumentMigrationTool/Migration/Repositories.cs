using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace DocumentMigrationTool.Migration
{
    static class Repositories
    {
        public static UnitOfWork UnitOfWork;

        public static void Initialise()
        {
            ConsoleHelpers.WriteTitle("Initialising repositories");
            Output.Write("Getting repositories... ");

            var context = new CmsDbContext("CmsDbContext");
            UnitOfWork = new UnitOfWork(context);

            ConsoleHelpers.WriteSuccessString("Done");
        }

        public static GenericRepository<T> GetRepository<T>() where T : DataStoreEntityBase
        {
            return UnitOfWork.GetRepository<T>();
        }
    }
}
