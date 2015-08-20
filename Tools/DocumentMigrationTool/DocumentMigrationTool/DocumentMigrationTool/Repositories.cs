using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace DocumentMigrationTool
{
    static class Repositories
    {
        private static UnitOfWork m_unitOfWork;

        public static void Initialise()
        {
            ConsoleHelpers.WriteTitle("Initialising repositories");
            Output.Write("Getting repositories... ");

            var context = new CmsDbContext("CmsDbContext");
            m_unitOfWork = new UnitOfWork(context);

            ConsoleHelpers.WriteSuccessString("Done");
        }

        public static GenericRepository<T> GetRepository<T>() where T : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<T>();
        }
    }
}
