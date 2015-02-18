using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportActionsRepository : EntityFrameworkRepositoryBase<ReportActions, int>, IReportActionsRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public ReportActionsRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
