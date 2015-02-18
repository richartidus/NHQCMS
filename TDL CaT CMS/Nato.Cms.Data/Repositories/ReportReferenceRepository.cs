using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportReferenceRepository : EntityFrameworkRepositoryBase<ReportReferences, int>, IReportReferencesRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public ReportReferenceRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
