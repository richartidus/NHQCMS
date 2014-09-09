using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Community model
    /// </summary>
    public class CommunityRepository : EntityFrameworkRepositoryBase<Community, int>, ICommunityRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        public CommunityRepository(string connectionStringName) : base(connectionStringName) { }
    }
}
