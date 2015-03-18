using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the <see cref="Group"/> entity
    /// </summary>
    public class GroupRepository : EntityFrameworkRepositoryBase<Group>, IGroupRepository
    {
        /// <summary>
        ///Constructor 
        /// </summary>
        /// <param name="context">Db context of repository will use</param>
        public GroupRepository(CmsDbContext context):base(context)
        {

        }

    }
}
