using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class AgendaActionRepository : GenericRepository<AgendaAction>, IAgendaActionRepository
    {
        public AgendaActionRepository(CmsDbContext context) : base(context) { }
    }
}