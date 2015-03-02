using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class AgendaActionRepository : EntityFrameworkRepositoryBase<AgendaAction, int>, IAgendaActionRepository
    {
        public AgendaActionRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}