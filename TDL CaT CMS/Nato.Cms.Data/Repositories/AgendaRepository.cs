using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    public class AgendaRepository : GenericRepository<Agenda>, IAgendaRepository
    {
        public AgendaRepository(CmsDbContext context) : base(context)
        {

        }
    }
}
