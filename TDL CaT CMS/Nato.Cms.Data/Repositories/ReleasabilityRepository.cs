using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Releasability model
    /// </summary>
    public class ReleasabilityRepository : EntityFrameworkRepositoryBase<Releasability, int>, IReleasabilityRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        public ReleasabilityRepository(string connectionStringName) : base(connectionStringName) { }
    }
}
