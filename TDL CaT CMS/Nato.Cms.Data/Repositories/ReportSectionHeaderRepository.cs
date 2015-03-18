using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportSectionHeaderRepository : EntityFrameworkRepositoryBase<ReportSectionHeader>, IReportSectionHeaderRepository
    {
        public ReportSectionHeaderRepository(CmsDbContext context) : base(context) { }
    }
}