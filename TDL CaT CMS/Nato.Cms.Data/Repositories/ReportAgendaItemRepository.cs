using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class ReportAgendaItemRepository : EntityFrameworkRepositoryBase<ReportAgendaItem>, IReportAgendaItemRepository
    {
        public ReportAgendaItemRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}