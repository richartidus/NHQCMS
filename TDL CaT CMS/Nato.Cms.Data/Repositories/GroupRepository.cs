using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the <see cref="Group"/> entity
    /// </summary>
    public class GroupRepository : EntityFrameworkRepositoryBase<Group, int>, IGroupRepository
    {
        /// <summary>
        ///Constructor 
        /// </summary>
        /// <param name="dbContext">Db context of repository will use</param>
        public GroupRepository(CmsDbContext dbContext):base(dbContext)
        {

        }

    }
}
