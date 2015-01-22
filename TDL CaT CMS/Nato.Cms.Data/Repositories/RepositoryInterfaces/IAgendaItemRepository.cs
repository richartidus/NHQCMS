using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Interface for accessing members of Agenda Items from within the Controllers
    /// </summary>
    public interface IAgendaItemRepository : IBasicRepository<AgendaItem, int> { }
}
