using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    public class AgendaRepository : EntityFrameworkRepositoryBase<Agenda>, IAgendaRepository
    {
        public AgendaRepository(CmsDbContext dbContext) : base(dbContext)
        {

        }
    }
}
