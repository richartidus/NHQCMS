using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the User model
    /// </summary>
    public class UserRepository : EntityFrameworkRepositoryBase<User, int>, IUserRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public UserRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
