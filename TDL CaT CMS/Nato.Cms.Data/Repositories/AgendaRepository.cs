using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the User model
    /// </summary>
    public class AgendaRepository : EntityFrameworkRepositoryBase<Agenda, int>, IAgendaRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public AgendaRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
