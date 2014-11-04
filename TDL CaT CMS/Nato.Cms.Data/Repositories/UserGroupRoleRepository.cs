using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the UserGroupRole model
    /// </summary>
    public class UserGroupRoleRepository : EntityFrameworkRepositoryBase<UserGroupRole, int>, IUserGroupRoleRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public UserGroupRoleRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
