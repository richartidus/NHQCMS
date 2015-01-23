using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the User model
    /// </summary>
    public class AgendaItemRepository : EntityFrameworkRepositoryBase<AgendaItem, int>, IAgendaItemRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public AgendaItemRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
