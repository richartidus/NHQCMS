using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    public class ReportRepository : EntityFrameworkRepositoryBase<Report, int>, IReportRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public ReportRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
