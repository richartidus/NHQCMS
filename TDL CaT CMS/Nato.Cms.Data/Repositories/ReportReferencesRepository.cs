using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportReferencesRepository : EntityFrameworkRepositoryBase<ReportReferences, int>, IReportReferencesRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public ReportReferencesRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
