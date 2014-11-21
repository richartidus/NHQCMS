using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Service model
    /// </summary>
    public class ServiceRepository : EntityFrameworkRepositoryBase<Service, int>, IServiceRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public ServiceRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
