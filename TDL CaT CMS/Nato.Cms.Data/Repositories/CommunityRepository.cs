using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Community model
    /// </summary>
    public class CommunityRepository : EntityFrameworkRepositoryBase<Community>, ICommunityRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">DbContext repository will use</param>
        public CommunityRepository(CmsDbContext context) : base(context) { }
    }
}
