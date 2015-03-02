using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the user model.
    /// </summary>
    public class AgendaReferenceRepository : EntityFrameworkRepositoryBase<AgendaReferences, int>, IAgendaReferenceRepository
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="dbContext">NAme of the connection string in the config file.</param>
        public AgendaReferenceRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
