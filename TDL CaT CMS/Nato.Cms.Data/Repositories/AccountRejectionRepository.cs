using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the AccountRejection model
    /// </summary>
    public class AccountRejectionRepository : EntityFrameworkRepositoryBase<AccountRejection, int>, IAccountRejectionRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file</param>
        public AccountRejectionRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
