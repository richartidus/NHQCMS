using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportReferencesRepository : EntityFrameworkRepositoryBase<ReportReference>, IReportReferencesRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Name of the connection string in the config file</param>
        public ReportReferencesRepository(CmsDbContext context) : base(context) { }
    }
}
